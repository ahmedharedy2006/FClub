using AutoMapper;
using FClub.Domain.Common;
using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.News;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using FClub.Infrastructure.Data;
using FClub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public class SectionRepository : Repository<Section, int>, ISectionRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public SectionRepository(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<RequestResponse<List<SectionDto>>> GetLatestSectionsAsync(SectionType type ,string languageCode, int count = 8)
        {
            try
            {
                if (count <= 0)
                    count = 8;

                var sections = await _context.Sections
                    .AsNoTracking()
                    .Where(s => s.IsActive&& s.Category== type)
                    .OrderByDescending(s => s.CreatedAt)
                    .Take(count)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,

                        // الترجمات الخاصة باللغة المطلوبة فقط
                        Translations = s.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new SectionTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),

                        // الألبومات المرتبطة بالقسم
                        Albums = s.Albums
                            .Where(a => a.IsActive)
                            .Select(a => new AlbumDto
                            {
                                Id = a.Id,
                                CoverImageUrl = a.CoverImageUrl,
                                AlbumDate = a.AlbumDate,
                                IsActive = a.IsActive,
                                DisplayOrder = a.DisplayOrder
                            }).ToList()
                    })
                    .Where(s => s.Translations.Any()) // فقط الأقسام التي تحتوي ترجمة للغة المطلوبة
                    .ToListAsync();

                return RequestResponse<List<SectionDto>>.Success(
                    sections,
                    $"Latest {count} sections retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<SectionDto>>.InternalServerError(
                    $"Error retrieving latest sections: {ex.Message}");
            }
        }

        public async Task<List<int>> GetAvailableNewsYearsAsync()
        {
            try
            {
                var years = await _context.Sections.AsNoTracking()
                    .Where(s => s.Category == SectionType.News && s.IsActive)
                    .Select(s => s.CreatedAt.Year)
                    .Distinct()
                    .OrderByDescending(year => year)
                    .ToListAsync();

                return years;
            }
            catch (Exception ex)
            {
                return new List<int>();
            }
        }
        public async Task<RequestResponse<List<SectionDto>>> GetAllSectionsAsync()
        {
            try
            {
                var sections = await _context.Sections.AsNoTracking()
                    .Where(s => s.IsActive)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        Translations = s.Translations.Select(t => new SectionTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .ToListAsync();

                return RequestResponse<List<SectionDto>>.Success(sections, "Sections retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<SectionDto>>.InternalServerError($"Error retrieving sections: {ex.Message}");
            }
        }
        public async Task<RequestResponse<List<SectionDto>>> GetSectionsAsync(SectionType sectionType)
        {
            try
            {
                var sections = await _context.Sections.AsNoTracking()
                    .Where(s => s.Category== sectionType)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        // فلترة الترجمات حسب اللغة المطلوبة فقط
                        Translations = s.Translations
                            .Select(t => new SectionTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .Where(s => s.Translations.Any()) // فقط الأقسام التي لها ترجمة باللغة المطلوبة
                    .ToListAsync();

                return RequestResponse<List<SectionDto>>.Success(sections, $"Localized sections retrieved successfully ");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<SectionDto>>.InternalServerError($"Error retrieving localized sections: {ex.Message}");
            }
        }
        public async Task<RequestResponse<PagedResultN<SectionDto>>> GetSectionsAsync(
        SectionType sectionType,
        string? searchTerm = null,
        int? year = null,
        int pageNumber = 1,
        int pageSize = 12)
        {
            try
            {
                // بناء الاستعلام الأساسي مع فلترة الترجمات
                var query = _context.Sections.AsNoTracking()
                    .Where(s => s.Category == sectionType)
                    .Where(s => s.Translations.Any()) // فلترة الترجمات هنا
                    .AsQueryable();

                // تطبيق البحث إذا وجد مصطلح بحث
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(s => s.Translations.Any(t =>
                        (t.LanguageCode == "ar" && t.Title.Contains(searchTerm)) ||
                        (t.LanguageCode == "en" && t.Title.Contains(searchTerm))));
                }

                // تطبيق البحث حسب السنة إذا كانت محددة
                if (year.HasValue && year > 0)
                {
                    query = query.Where(s => s.CreatedAt.Year == year.Value);
                }

                // الحصول على العدد الإجمالي قبل الترحيل الصفحي
                var totalCount = await query.CountAsync();

                // تطبيق الترحيل الصفحي مع الترتيب
                var sections = await query
                    .OrderByDescending(s => s.CreatedAt) // أو أي ترتيب مناسب
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        Translations = s.Translations
                            .Select(t => new SectionTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // إنشاء النتيجة المرحلة
                var pagedResult = new PagedResultN<SectionDto>
                {
                    Items = sections,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                return RequestResponse<PagedResultN<SectionDto>>.Success(
                    pagedResult,
                    $"Sections retrieved successfully. Total: {totalCount}");
            }
            catch (Exception ex)
            {
                return RequestResponse<PagedResultN<SectionDto>>.InternalServerError(
                    $"Error retrieving sections: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<SectionDto>>> GetLocalizedSectionsAsync(string languageCode)
        {
            try
            {
                var sections = await _context.Sections.AsNoTracking()
                    .Where(s => s.IsActive)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        // فلترة الترجمات حسب اللغة المطلوبة فقط
                        Translations = s.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new SectionTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .Where(s => s.Translations.Any()) // فقط الأقسام التي لها ترجمة باللغة المطلوبة
                    .ToListAsync();

                return RequestResponse<List<SectionDto>>.Success(sections, $"Localized sections retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<SectionDto>>.InternalServerError($"Error retrieving localized sections: {ex.Message}");
            }
        }
  
        public async Task<RequestResponse<SectionDto>> GetLocalizedSectionByIdAsync(int id, string languageCode)
        {
            try
            {
                var section = await _context.Sections.AsNoTracking()
                    .Where(s => s.Id == id && s.IsActive)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        // فلترة الترجمات حسب اللغة المطلوبة فقط
                        Translations = s.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new SectionTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (section == null)
                    return RequestResponse<SectionDto>.NotFound("Section not found");

                if (!section.Translations.Any())
                    return RequestResponse<SectionDto>.NotFound($"No translation found for language {languageCode}");

                return RequestResponse<SectionDto>.Success(section, "Localized section retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<SectionDto>.InternalServerError($"Error retrieving localized section: {ex.Message}");
            }
        }

        public async Task<RequestResponse<SectionDto>> GetLocalizedSectionByTypeAsync(SectionType sectionType, string languageCode)
        {
            try
            {
                var section = await _context.Sections.AsNoTracking()
                    .Where(s => s.IsActive && s.Category == sectionType)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        // فلترة الترجمات حسب اللغة المطلوبة فقط
                        Translations = s.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new SectionTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .Where(s => s.Translations.Any()) // فقط الأقسام التي لها ترجمة باللغة المطلوبة
                    .FirstOrDefaultAsync();

                if (section == null)
                {
                    // استخدام LogInformation بدلاً من LogWarning للحالات الطبيعية
                    return RequestResponse<SectionDto>.Success(null, $"No active section found for type {sectionType} with language {languageCode}");
                }

                return RequestResponse<SectionDto>.Success(section, $"Localized section of type {sectionType} retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<SectionDto>.InternalServerError($"Error retrieving localized section by type: {ex.Message}");
            }
        }
        public async Task<RequestResponse<SectionDto>> GetSectionByTypeAdminAsync(SectionType sectionType)
        {
            try
            {
                var section = await _context.Sections.AsNoTracking()
                    .Where(s => s.IsActive && s.Category == sectionType)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        // فلترة الترجمات حسب اللغة المطلوبة فقط
                        Translations = s.Translations
                            .Select(t => new SectionTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .Where(s => s.Translations.Any()) // فقط الأقسام التي لها ترجمة باللغة المطلوبة
                    .FirstOrDefaultAsync();

                if (section == null)
                    return RequestResponse<SectionDto>.NotFound($"No active section found for type {sectionType}");

                return RequestResponse<SectionDto>.Success(section, $"Localized section of type {sectionType} retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<SectionDto>.InternalServerError($"Error retrieving localized section by type: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<SectionDto>>> GetLocalizedSectionsByCategoryAsync(SectionType category, string languageCode)
        {
            try
            {
                var sections = await _context.Sections.AsNoTracking()
                    .Where(s => s.IsActive && s.Category == category)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        // فلترة الترجمات حسب اللغة المطلوبة فقط
                        Translations = s.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new SectionTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .Where(s => s.Translations.Any()) // فقط الأقسام التي لها ترجمة باللغة المطلوبة
                    .ToListAsync();

                if (!sections.Any())
                {
                    return RequestResponse<List<SectionDto>>.Success(
                        new List<SectionDto>(),
                        $"No localized sections found for category {category} with language {languageCode}");
                }

                return RequestResponse<List<SectionDto>>.Success(
                    sections,
                    $"Localized sections in category {category} retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<SectionDto>>.InternalServerError($"Error retrieving localized sections by category: {ex.Message}");
            }
        }
        public async Task<RequestResponse<SectionDto?>> GetLocalizedSectionByCategoryAsync(SectionType category, string languageCode)
        {
            try
            {
                var section = await _context.Sections.AsNoTracking()
                    .Where(s => s.IsActive && s.Category == category)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        // فلترة الترجمات حسب اللغة المطلوبة فقط
                        Translations = s.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new SectionTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .Where(s => s.Translations.Any()) // فقط الأقسام التي لها ترجمة باللغة المطلوبة
                    .FirstOrDefaultAsync(); // إرجاع عنصر واحد فقط أو null

                if (section == null)
                {
                    return RequestResponse<SectionDto?>.Fail(
                        $"No localized section found for category {category} with language {languageCode}");
                }

                return RequestResponse<SectionDto?>.Success(
                    section, // إرجاع العنصر الفردي وليس قائمة
                    $"Localized section in category {category} retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<SectionDto?>.InternalServerError($"Error retrieving localized section by category: {ex.Message}");
            }
        }
        public async Task<RequestResponse<List<SectionDto>>> GetSectionsByCategoryAsync(SectionType category)
        {
            try
            {
                //_logger.LogDebug("Getting sections by category: {Category}", category);

                // بناء الاستعلام الأساسي مع التصفية حسب النوع والنشاط
                var sections = await _context.Sections.AsNoTracking()
                    .Where(s => s.IsActive && s.Category == category)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        Translations = s.Translations.Select(t => new SectionTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .ToListAsync();

                if (!sections.Any())
                {
                    //_logger.LogInformation("No active sections found for category: {Category}", category);
                    return RequestResponse<List<SectionDto>>.Success(
                        new List<SectionDto>(),
                        $"No sections found for category {category}");
                }

                //_logger.LogInformation("Successfully retrieved {Count} sections for category {Category}",
                //    sections.Count, category);

                return RequestResponse<List<SectionDto>>.Success(
                    sections,
                    $"Sections in category {category} retrieved successfully");
            }
            catch (OperationCanceledException)
            {
                //_logger.LogWarning("Operation was cancelled while retrieving sections for category: {Category}", category);
                return RequestResponse<List<SectionDto>>.Fail("Operation was cancelled");
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error retrieving sections by category: {Category}", category);
                return RequestResponse<List<SectionDto>>.InternalServerError(
                    $"Error retrieving sections by category: {ex.Message}");
            }
        }
        public async Task<RequestResponse<SectionDto>> GetSectionByTypeAsync(SectionType sectionType)
        {
            try
            {
                //_logger.LogDebug("Getting single section by type: {SectionType}", sectionType);

                // البحث عن أول قسم نشط من النوع المطلوب
                var section = await _context.Sections.AsNoTracking()
                    .Where(s => s.IsActive && s.Category == sectionType)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        Translations = s.Translations.Select(t => new SectionTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (section == null)
                {
                    //_logger.LogWarning("No active section found for type: {SectionType}", sectionType);
                    return RequestResponse<SectionDto>.NotFound($"No active section found for type {sectionType}");
                }

                //_logger.LogInformation("Successfully retrieved section {SectionId} of type {SectionType}",
                //    section.Id, sectionType);

                return RequestResponse<SectionDto>.Success(
                    section,
                    $"Section of type {sectionType} retrieved successfully");
            }
            catch (OperationCanceledException)
            {
                //_logger.LogWarning("Operation was cancelled while retrieving section by type: {SectionType}", sectionType);
                return RequestResponse<SectionDto>.Fail("Operation was cancelled");
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error retrieving section by type: {SectionType}", sectionType);
                return RequestResponse<SectionDto>.InternalServerError(
                    $"Error retrieving section by type: {ex.Message}");
            }
        }
        public async Task<RequestResponse<SectionDto>> GetSectionByIdAsync(int id)
        {
            try
            {
                var section = await _context.Sections.AsNoTracking()
                    .Where(s => s.Id == id && s.IsActive)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        Translations = s.Translations.Select(t => new SectionTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList(),
                        Albums = s.Albums.Where(a => a.IsActive).Select(a => new AlbumDto
                        {
                            Id = a.Id,
                            CoverImageUrl = a.CoverImageUrl,
                            AlbumDate = a.AlbumDate,
                            IsActive = a.IsActive,
                            DisplayOrder = a.DisplayOrder
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (section == null)
                    return RequestResponse<SectionDto>.NotFound("Section not found");

                return RequestResponse<SectionDto>.Success(section, "Section retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<SectionDto>.InternalServerError($"Error retrieving section: {ex.Message}");
            }
        }
        
               public async Task<RequestResponse<SectionDto>> CreateNewsSectionAsync(CreateNewsDto createDto)
        {
            try
            {
                // Extract language codes and titles for comparison
                var createDtoTranslations = createDto.Translations?.ToList() ?? new List<SectionTranslationDto>();
                var languageCodes = createDtoTranslations.Select(t => t.LanguageCode).ToList();
                var titles = createDtoTranslations.Select(t => t.Title).ToList();

                //// Check for existing sections with similar translations
                //var existingSection = await _context.Sections
                //    .Include(s => s.Translations)
                //    .Where(s => s.IsActive&&s.Category==createDto.Category)
                //    .Where(s => s.Translations.Any(t =>
                //        languageCodes.Contains(t.LanguageCode) &&
                //        titles.Contains(t.Title)))
                //    .AnyAsync();

                //if (existingSection)
                //    return RequestResponse<SectionDto>.Conflict("Section with similar translation already exists");

                // Rest of your code remains the same...
                var section = _mapper.Map<Section>(_mapper.Map<CreateSectionDto>(createDto));
                section.CreatedAt = DateTime.UtcNow;
                section.IsActive = true;

                if (createDto.Translations != null)
                {
                    section.Translations = createDto.Translations.Select(t => new SectionTranslation
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode
                    }).ToList();
                }

                _context.Sections.Add(section);
                await _context.SaveChangesAsync();

                var result = await _context.Sections
                     .Where(s => s.Id == section.Id)
                     .Select(s => new SectionDto
                     {
                         Id = s.Id,
                         ImageUrl = s.ImageUrl,
                         Category = s.Category,
                         IsActive = s.IsActive,
                         CreatedAt = s.CreatedAt,
                         UpdatedAt = s.UpdatedAt,
                         Translations = s.Translations.Select(t => new SectionTranslationDto
                         {
                             Title = t.Title,
                             Description = t.Description,
                             LanguageCode = t.LanguageCode
                         }).ToList()
                     })
                     .FirstOrDefaultAsync();

                return RequestResponse<SectionDto>.Success(result, "Section created successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<SectionDto>.InternalServerError($"Error creating section: {ex.Message}");
            }
        }
        public async Task<RequestResponse<SectionDto>> CreateSectionAsync(CreateSectionDto createDto)
        {
            try
            {
                // Extract language codes and titles for comparison
                var createDtoTranslations = createDto.Translations?.ToList() ?? new List<SectionTranslationDto>();
                var languageCodes = createDtoTranslations.Select(t => t.LanguageCode).ToList();
                var titles = createDtoTranslations.Select(t => t.Title).ToList();

                //// Check for existing sections with similar translations
                //var existingSection = await _context.Sections
                //    .Include(s => s.Translations)
                //    .Where(s => s.IsActive&&s.Category==createDto.Category)
                //    .Where(s => s.Translations.Any(t =>
                //        languageCodes.Contains(t.LanguageCode) &&
                //        titles.Contains(t.Title)))
                //    .AnyAsync();

                //if (existingSection)
                //    return RequestResponse<SectionDto>.Conflict("Section with similar translation already exists");

                // Rest of your code remains the same...
                var section = _mapper.Map<Section>(createDto);
                section.CreatedAt = DateTime.UtcNow;
                section.IsActive = true;

                if (createDto.Translations != null)
                {
                    section.Translations = createDto.Translations.Select(t => new SectionTranslation
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode
                    }).ToList();
                }

                _context.Sections.Add(section);
                await _context.SaveChangesAsync();

                var result = await _context.Sections
                     .Where(s => s.Id == section.Id)
                     .Select(s => new SectionDto
                     {
                         Id = s.Id,
                         ImageUrl = s.ImageUrl,
                         Category = s.Category,
                         IsActive = s.IsActive,
                         CreatedAt = s.CreatedAt,
                         UpdatedAt = s.UpdatedAt,
                         Translations = s.Translations.Select(t => new SectionTranslationDto
                         {
                             Title = t.Title,
                             Description = t.Description,
                             LanguageCode = t.LanguageCode
                         }).ToList()
                     })
                     .FirstOrDefaultAsync();

                return RequestResponse<SectionDto>.Success(result, "Section created successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<SectionDto>.InternalServerError($"Error creating section: {ex.Message}");
            }
        }
   
        public async Task<RequestResponse<SectionDto>> UpdateSectionAsync(int id, UpdateSectionDto updateDto)
        {
            try
            {
                var section = await _context.Sections
                    .Include(s => s.Translations)
                    .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);

                if (section == null)
                    return RequestResponse<SectionDto>.NotFound("Section not found");

                // ✅ تحديث الخصائص الأساسية
                section.ImageUrl = updateDto.ImageUrl;
                section.UpdatedAt = DateTime.UtcNow;

                // ✅ تحديث الترجمات - الطريقة البسيطة
                if (updateDto.Translations != null)
                {
                    // إزالة جميع الترجمات القديمة
                    _context.SectionTranslations.RemoveRange(section.Translations);

                    // إضافة الترجمات الجديدة
                    section.Translations = updateDto.Translations.Select(t => new SectionTranslation
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode,
                        SectionId = id
                    }).ToList();
                }

                await _context.SaveChangesAsync();

                // ✅ جلب البيانات المحدثة
                var result = await _context.Sections
                    .Where(s => s.Id == id)
                    .Select(s => new SectionDto
                    {
                        Id = s.Id,
                        ImageUrl = s.ImageUrl,
                        Category = s.Category,
                        IsActive = s.IsActive,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        Translations = s.Translations.Select(t => new SectionTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                return RequestResponse<SectionDto>.Success(result, "Section updated successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<SectionDto>.InternalServerError($"Error updating section: {ex.Message}");
            }
        }
        public async Task<RequestResponse<bool>> DeleteSectionAsync(int id)
        {
            try
            {
                var section = await _context.Sections
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (section == null)
                    return RequestResponse<bool>.NotFound("Section not found");
                _dbSet.Remove(section);
                //// Soft Delete
                //section.IsActive = false;

                await _context.SaveChangesAsync();

                return RequestResponse<bool>.Success(true, "Section deleted successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Error deleting section: {ex.Message}");
            }
        }
        //public async Task<RequestResponse<SectionDto>> UpdateSectionAsync(int id, UpdateSectionDto updateDto)
        //{
        //    try
        //    {
        //        var section = await _context.Sections
        //            .Include(s => s.Translations)
        //            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);

        //        if (section == null)
        //            return RequestResponse<SectionDto>.NotFound("Section not found");

        //        // التحقق من التكرار (استثناء القسم الحالي)
        //        var duplicateExists = await _context.Sections
        //            //.Include(s => s.Translations)
        //            .AnyAsync(s => s.Id != id &&
        //                s.Translations.Any(t =>
        //                    updateDto.Translations.Any(ut =>
        //                        ut.LanguageCode == t.LanguageCode &&
        //                        ut.Title == t.Title)) &&
        //                s.IsActive);

        //        if (duplicateExists)
        //            return RequestResponse<SectionDto>.Conflict("Another section with similar translation already exists");

        //        // استخدام AutoMapper للتحديث
        //        _mapper.Map(updateDto, section);
        //        section.UpdatedAt = DateTime.UtcNow;

        //        // تحديث الترجمات
        //        if (updateDto.Translations != null)
        //        {
        //            // إزالة الترجمات القديمة
        //            _context.SectionTranslations.RemoveRange(section.Translations);

        //            // إضافة الترجمات الجديدة
        //            section.Translations = updateDto.Translations.Select(t => new SectionTranslation
        //            {
        //                Title = t.Title,
        //                Description = t.Description,
        //                LanguageCode = t.LanguageCode,
        //                SectionId = id
        //            }).ToList();
        //        }

        //        await _context.SaveChangesAsync();

        //         // Explicit Projection بعد التحديث
        //                    var result = await _context.Sections
        //         .Where(s => s.Id == id)
        //         .Select(s => new SectionDto
        //         {
        //             Id = s.Id,
        //             ImageUrl = s.ImageUrl,
        //             Category = s.Category,
        //             IsActive = s.IsActive,
        //             CreatedAt = s.CreatedAt,
        //             UpdatedAt = s.UpdatedAt,
        //             Translations = s.Translations.Select(t => new SectionTranslationDto
        //             {
        //                 Title = t.Title,
        //                 Description = t.Description,
        //                 LanguageCode = t.LanguageCode
        //             }).ToList()
        //         })
        //         .FirstOrDefaultAsync();

        //        return RequestResponse<SectionDto>.Success(result, "Section updated successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return RequestResponse<SectionDto>.InternalServerError($"Error updating section: {ex.Message}");
        //    }
        //}




    }
}