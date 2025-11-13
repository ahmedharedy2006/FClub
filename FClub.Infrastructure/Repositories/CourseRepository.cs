using AutoMapper;
using FClub.Domain.Common;
using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using FClub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public class CourseRepository : Repository<Course, int>, ICourseRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CourseRepository(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<RequestResponse<List<CourseDto>>> GetLatestCoursesAsync(string languageCode, int count = 8)
        {
            try
            {
                if (count <= 0)
                    count = 8;

                var courses = await _context.Courses
                    .AsNoTracking()
                    .Include(c => c.Translations)
                    .OrderByDescending(c => c.StartDate)
                    .Take(count)
                    .Select(c => new CourseDto
                    {
                        Id = c.Id,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        CoverImageUrl = c.CoverImageUrl,
                        AttachmentPath = c.AttachmentPath,

                        Translations = c.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new CourseTranslationDto
                            {
                                Title = t.Title,
                                Location = t.Location,
                                Description = t.Description,
                                Specialization = t.Specialization,
                                LanguageCode = t.LanguageCode
                            }).ToList()
                    })
                    .Where(c => c.Translations.Any()) // تجاهل الكورسات التي لا تحتوي على ترجمة باللغة المطلوبة
                    .ToListAsync();

                return RequestResponse<List<CourseDto>>.Success(
                    courses,
                    $"Latest {count} courses retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<CourseDto>>.InternalServerError(
                    $"Error retrieving latest courses: {ex.Message}");
            }
        }

        public async Task<MediaAlbum> CreateCourseAlbumAsync(int courseId)
        {
            var courseEntity = await _context.Courses.FindAsync(courseId);
            if (courseEntity == null)
                throw new ArgumentException("Course not found");

            var album = new MediaAlbum
            {
                Title = $"ألبوم صور الدورة {courseId}",
                Description = $"ألبوم الصور الخاص بدورة {courseId}",
                Type = MediaType.Image,
                IsActive = true,
                DisplayOrder = 0,
                AlbumDate = DateTime.UtcNow,
                CourseId = courseId,
                CreatedAt = DateTime.UtcNow
            };

            _context.MediaAlbums.Add(album);
            await _context.SaveChangesAsync();
            return album;
        }

        public async Task<List<Media>> AddMediaToCourseAlbumAsync(int courseId, List<CreateMediaDto> mediaDtos)
        {
            var album = await GetCourseAlbumAsync(courseId) ?? await CreateCourseAlbumAsync(courseId);

            // الحصول على آخر ترتيب
            var lastDisplayOrder = await _context.Media
                .Where(m => m.MediaAlbumId == album.Id)
                .MaxAsync(m => (int?)m.DisplayOrder) ?? 0;

            var mediaList = new List<Media>();
            var currentOrder = lastDisplayOrder + 1;

            foreach (var mediaDto in mediaDtos)
            {
                var media = _mapper.Map<Media>(mediaDto);
                media.MediaAlbumId = album.Id;
                media.DisplayOrder = currentOrder++;
                media.CreatedAt = DateTime.UtcNow;

                mediaList.Add(media);
            }

            await _context.Media.AddRangeAsync(mediaList);

            // تحديث صورة الغلاف إذا كانت فارغة
            if (string.IsNullOrEmpty(album.CoverImageUrl) && mediaList.Any())
            {
                album.CoverImageUrl = mediaList.First().Url;
                album.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return mediaList;
        }

        public async Task<bool> DeleteMediaFromCourseAsync(int mediaId)
        {
            var media = await _context.Media.FindAsync(mediaId);
            if (media == null)
                return false;

            _context.Media.Remove(media);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<RequestResponse<List<CourseDto>>> GetAllCoursesAsync()
        {
            try
            {
                var courses = await _context.Courses.AsNoTracking()
                    .Include(c => c.Translations)
                    .OrderByDescending(c => c.StartDate)
                    .Select(c => new CourseDto
                    {
                        Id = c.Id,
                     
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        CoverImageUrl=c.CoverImageUrl,
                        AttachmentPath = c.AttachmentPath,
                        Translations = c.Translations.Select(t => new CourseTranslationDto
                        {
                            Title = t.Title,
                            Location=t.Location,
                            Description = t.Description,
                            Specialization=t.Specialization,
                            LanguageCode = t.LanguageCode
                        }).ToList()
                     
                    })
                    .ToListAsync();

                return RequestResponse<List<CourseDto>>.Success(courses, "Courses retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<CourseDto>>.InternalServerError($"Error retrieving courses: {ex.Message}");
            }
        }
        //    public async Task<RequestResponse<List<CourseDto>>> GetAllCoursesPagedAsync(
        //int pageNumber = 1, int pageSize = 10, string? filter = null)
        //    {
        //        try
        //        {
        //            var query = _context.Courses
        //                .Include(c => c.Translations)
        //                .AsQueryable();

        //            // ✅ تطبيق الفلترة
        //            if (!string.IsNullOrEmpty(filter))
        //            {
        //                query = query.Where(c =>
        //                    c.Translations.FirstOrDefault().Specialization.Contains(filter) ||
        //                    c.Translations.FirstOrDefault().Title.Contains(filter) ||
        //                    c.Translations.FirstOrDefault().Location.Contains(filter));
        //            }

        //            var totalCount = await query.CountAsync();

        //            var data = await query
        //                .OrderByDescending(c => c.StartDate)
        //                .Skip((pageNumber - 1) * pageSize)
        //                .Take(pageSize)
        //                .Select(c => new CourseDto
        //                {
        //                    Id = c.Id,
        //                    StartDate = c.StartDate,
        //                    EndDate = c.EndDate,
        //                    AttachmentPath = c.AttachmentPath,
        //                    Translations = c.Translations.Select(t => new CourseTranslationDto
        //                    {
        //                        Title = t.Title,
        //                        Description = t.Description,
        //                        LanguageCode = t.LanguageCode,
        //                        Specialization = t.Specialization,
        //                        Location= t.Location,

        //                    }).ToList(),

        //                })
        //                .ToListAsync();

        //            return RequestResponse<List<CourseDto>>.Success(
        //                data,
        //                "Courses retrieved successfully");
        //        }
        //        catch (Exception ex)
        //        {
        //            return RequestResponse<List<CourseDto>>.InternalServerError(
        //                $"Error retrieving courses: {ex.Message}");
        //        }
        //    }
        public async Task<RequestResponse<PagedResultN<CourseDto>>> GetAllCoursesPagedAsync(
        int pageNumber = 1, int pageSize = 10, string? filter = null)
        {
            try
            {
                var query = _context.Courses.AsNoTracking()
                    .Include(c => c.Translations)
                    .AsQueryable();

                // ✅ تطبيق الفلترة
                if (!string.IsNullOrEmpty(filter))
                {
                    query = query.Where(c =>
                        c.Translations.FirstOrDefault().Specialization.Contains(filter) ||
                        c.Translations.FirstOrDefault().Title.Contains(filter) ||
                        c.Translations.FirstOrDefault().Location.Contains(filter));
                }

                var totalCount = await query.CountAsync();

                var data = await query
                    .OrderByDescending(c => c.StartDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(c => new CourseDto
                    {
                        Id = c.Id,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        AttachmentPath = c.AttachmentPath,
                        Translations = c.Translations.Select(t => new CourseTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode,
                            Specialization = t.Specialization,
                            Location = t.Location,
                        }).ToList(),
                    })
                    .ToListAsync();

                var pagedResult = new PagedResultN<CourseDto>
                {
                    Items = data,
                    TotalCount = totalCount,  // ✅ استخدام العدد الإجمالي
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                return RequestResponse<PagedResultN<CourseDto>>.Success(
                    pagedResult,
                    "Courses retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<PagedResultN<CourseDto>>.InternalServerError(
                    $"Error retrieving courses: {ex.Message}");
            }
        }
        public async Task<RequestResponse<PagedResultN<CourseDto>>> GetLocalizedCoursesPagedAsync(
    string languageCode,
    int pageNumber = 1,
    int pageSize = 6)
        {
            try
            {
                // الحصول على الاستعلام الأساسي بدون تنفيذ
                var baseQuery = _context.Courses.AsNoTracking()
                    .Include(c => c.Translations)
                    .Where(c => c.Translations.Any(t => t.LanguageCode == languageCode))
                    .OrderByDescending(c => c.StartDate)
                    .Select(c => new CourseDto
                    {
                        Id = c.Id,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        AttachmentPath = c.AttachmentPath,
                        Translations = c.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new CourseTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode,
                                Location = t.Location,
                                Specialization = t.Specialization
                            }).ToList(),
                      
                    });

                // الحصول على العدد الكلي
                var totalCount = await baseQuery.CountAsync();

                // تطبيق الـ Pagination
                var courses = await baseQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // إنشاء النتيجة المصفوفة
                var pagedResult = new PagedResultN<CourseDto>
                {
                    Items = courses,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                return RequestResponse<PagedResultN<CourseDto>>.Success(
                    pagedResult,
                    $"Localized courses retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<PagedResultN<CourseDto>>.InternalServerError(
                    $"Error retrieving localized courses: {ex.Message}");
            }
        }
        public async Task<RequestResponse<List<CourseDto>>> GetLocalizedCoursesAsync(string languageCode)
        {
            try
            {
                var courses = await _context.Courses.AsNoTracking()
                    .Include(c => c.Translations)
                   
                    .OrderByDescending(c => c.StartDate)
                    .Select(c => new CourseDto
                    {
                        Id = c.Id,
                     
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        CoverImageUrl = c.CoverImageUrl,
                        AttachmentPath = c.AttachmentPath,
                        Translations = c.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new CourseTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode
                            }).ToList(),
                    })
                    .Where(c => c.Translations.Any())
                    .ToListAsync();

                return RequestResponse<List<CourseDto>>.Success(courses, $"Localized courses retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<CourseDto>>.InternalServerError($"Error retrieving localized courses: {ex.Message}");
            }
        }

        public async Task<RequestResponse<CourseDto>> GetLocalizedCourseByIdAsync(int id, string languageCode)
        {
            try
            {
                var course = await _context.Courses.AsNoTracking()
                    .Where(c => c.Id == id)
                    .Include(c => c.Translations)
                    .Select(c => new CourseDto
                    {
                        Id = c.Id,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        CoverImageUrl = c.CoverImageUrl,
                        AttachmentPath = c.AttachmentPath,
                        Translations = c.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new CourseTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode,
                                Location = t.Location,
                                Specialization = t.Specialization
                                
                            }).ToList(),
                    })
                    .FirstOrDefaultAsync();

                if (course == null)
                    return RequestResponse<CourseDto>.NotFound("Course not found");

                if (!course.Translations.Any())
                    return RequestResponse<CourseDto>.NotFound($"No translation found for language {languageCode}");

                return RequestResponse<CourseDto>.Success(course, "Localized course retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<CourseDto>.InternalServerError($"Error retrieving localized course: {ex.Message}");
            }
        }

        public async Task<RequestResponse<CourseDto>> GetCourseByIdAsync(int id)
        {
            try
            {
                var course = await _context.Courses.AsNoTracking()
                    .Where(c => c.Id == id)
                    .Include(c => c.Translations)
                    .Select(c => new CourseDto
                    {
                        Id = c.Id,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        CoverImageUrl=c.CoverImageUrl,
                        AttachmentPath = c.AttachmentPath,
                        Translations = c.Translations.Select(t => new CourseTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode,
                            Specialization = t.Specialization,
                            Location=t.Location,
                        }).ToList(),
                    
                    })
                    .FirstOrDefaultAsync();

                if (course == null)
                    return RequestResponse<CourseDto>.NotFound("Course not found");

                return RequestResponse<CourseDto>.Success(course, "Course retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<CourseDto>.InternalServerError($"Error retrieving course: {ex.Message}");
            }
        }

        public async Task<RequestResponse<CourseDto>> CreateCourseAsync(CreateCourseDto createDto)
        {
            try
            {
                var courseEntity = _mapper.Map<Course>(createDto);
                courseEntity.CoverImageUrl = createDto.CoverImageUrl;

                // إضافة الترجمات
                if (createDto.Translations != null)
                {
                    courseEntity.Translations = createDto.Translations.Select(t => new CourseTranslation
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode,
                        Specialization= t.Specialization,
                        
                        Location = t.Location,
                    }).ToList();
                }

              

                _context.Courses.Add(courseEntity);
                await _context.SaveChangesAsync();

                // جلب البيانات بعد الحفظ
                var result = await GetCourseByIdAsync(courseEntity.Id);
                return result;
            }
            catch (Exception ex)
            {
                return RequestResponse<CourseDto>.InternalServerError($"Error creating course: {ex.Message}");
            }
        }

        public async Task<RequestResponse<CourseDto>> UpdateCourseAsync(int id, UpdateCourseDto updateDto)
        {
            try
            {
                var courseEntity = await _context.Courses
                    .Include(c => c.Translations)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (courseEntity == null)
                    return RequestResponse<CourseDto>.NotFound("Course not found");

           
                courseEntity.StartDate = updateDto.StartDate;
                courseEntity.EndDate = updateDto.EndDate;
                courseEntity.AttachmentPath = updateDto.AttachmentPath;
                courseEntity.CoverImageUrl = updateDto.CoverImageUrl;
                // تحديث الترجمات
                if (updateDto.Translations != null)
                {
                    _context.CourseTranslations.RemoveRange(courseEntity.Translations);
                    courseEntity.Translations = updateDto.Translations.Select(t => new CourseTranslation
                    {
                        Title = t.Title,
                        Description = t.Description,
                        LanguageCode = t.LanguageCode,
                        Location=t.Location,
                        Specialization = t.Specialization,
                        CourseId = id
                    }).ToList();
                }

                await _context.SaveChangesAsync();

                // جلب البيانات المحدثة
                var result = await GetCourseByIdAsync(id);
                return result;
            }
            catch (Exception ex)
            {
                return RequestResponse<CourseDto>.InternalServerError($"Error updating course: {ex.Message}");
            }
        }

        public async Task<RequestResponse<bool>> DeleteCourseAsync(int id)
        {
            try
            {
                var courseEntity = await _context.Courses
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (courseEntity == null)
                    return RequestResponse<bool>.NotFound("Course not found");

                _context.Courses.Remove(courseEntity);
                await _context.SaveChangesAsync();

                return RequestResponse<bool>.Success(true, "Course deleted successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Error deleting course: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<CourseDto>>> GetUpcomingCoursesAsync(int daysAhead = 30)
        {
            try
            {
                var startDate = DateTime.UtcNow;
                var endDate = startDate.AddDays(daysAhead);

                var courses = await _context.Courses.AsNoTracking()
                    .Where(c => c.StartDate >= startDate && c.StartDate <= endDate)
                    .Include(c => c.Translations)
                    .OrderBy(c => c.StartDate)
                    .Select(c => new CourseDto
                    {
                        Id = c.Id,
                      
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        AttachmentPath = c.AttachmentPath,
                        Translations = c.Translations.Select(t => new CourseTranslationDto
                        {
                            Title = t.Title,
                            Description = t.Description,
                            LanguageCode = t.LanguageCode,
                            Specialization = t.Specialization,
                            Location= t.Location,
                        }).ToList(),
                     
                    })
                    .ToListAsync();

                return RequestResponse<List<CourseDto>>.Success(courses, "Upcoming courses retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<CourseDto>>.InternalServerError($"Error retrieving upcoming courses: {ex.Message}");
            }
        }

        public async Task<RequestResponse<List<CourseDto>>> GetLocalizedUpcomingCoursesAsync(string languageCode, int daysAhead = 30)
        {
            try
            {
                var startDate = DateTime.UtcNow;
                var endDate = startDate.AddDays(daysAhead);

                var courses = await _context.Courses.AsNoTracking()
                    .Where(c => c.StartDate >= startDate && c.StartDate <= endDate)
                    .Include(c => c.Translations)
                    .OrderBy(c => c.StartDate)
                    .Select(c => new CourseDto
                    {
                        Id = c.Id,
                     
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        AttachmentPath = c.AttachmentPath,
                        Translations = c.Translations
                            .Where(t => t.LanguageCode == languageCode)
                            .Select(t => new CourseTranslationDto
                            {
                                Title = t.Title,
                                Description = t.Description,
                                LanguageCode = t.LanguageCode,
                                Location = t.Location,
                                Specialization = t.Specialization
                            }).ToList(),
                   
                    })
                    .Where(c => c.Translations.Any())
                    .ToListAsync();

                return RequestResponse<List<CourseDto>>.Success(courses, $"Localized upcoming courses retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<CourseDto>>.InternalServerError($"Error retrieving localized upcoming courses: {ex.Message}");
            }
        }

        public async Task<MediaAlbum?> GetCourseAlbumAsync(int courseId)
        {
            return await _context.MediaAlbums
                .Include(ma => ma.MediaItems)
                .FirstOrDefaultAsync(ma => ma.CourseId == courseId && ma.IsActive);
        }

        public async Task<RequestResponse<List<MediaDto>>> AddMultipleMediaToCourseAsync(int courseId, List<CreateMediaDto> mediaDtos)
        {
            try
            {
                var album = await GetCourseAlbumAsync(courseId);
                if (album == null)
                    return RequestResponse<List<MediaDto>>.NotFound("No active album found for this course");

                var mediaList = new List<Media>();
                var startOrder = await _context.Media
                    .Where(m => m.MediaAlbumId == album.Id)
                    .MaxAsync(m => (int?)m.DisplayOrder) ?? 0;

                foreach (var mediaDto in mediaDtos)
                {
                    var media = _mapper.Map<Media>(mediaDto);
                    media.MediaAlbumId = album.Id;
                    media.DisplayOrder = ++startOrder;
                    media.CreatedAt = DateTime.UtcNow;

                    mediaList.Add(media);
                }

                _context.Media.AddRange(mediaList);
                await _context.SaveChangesAsync();

                // تحديث صورة الغلاف إذا كانت فارغة
                if (string.IsNullOrEmpty(album.CoverImageUrl) && mediaList.Any())
                {
                    album.CoverImageUrl = mediaList.First().Url;
                    await _context.SaveChangesAsync();
                }

                var result = _mapper.Map<List<MediaDto>>(mediaList);
                return RequestResponse<List<MediaDto>>.Success(result, "Media added successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<List<MediaDto>>.InternalServerError($"Error adding media: {ex.Message}");
            }
        }

        public async Task<List<MediaDto>> GetCourseMediaAsync(int courseId)
        {
            try
            {
                var album = await GetCourseAlbumAsync(courseId);
                if (album == null)
                    return new List<MediaDto>();

                var mediaItems = await _context.Media.AsNoTracking()
                    .Where(m => m.MediaAlbumId == album.Id)
                    .OrderBy(m => m.DisplayOrder)
                    .Select(m => new MediaDto
                    {
                        Id = m.Id,
                        Url = m.Url,
                        ThumbnailUrl = m.ThumbnailUrl,
                        CaptionAr = m.CaptionAr,
                        DisplayOrder = m.DisplayOrder,
                        Type = m.Type,
                        CreatedAt = m.CreatedAt,
                        UpdatedAt = m.UpdatedAt
                    })
                    .ToListAsync();

                return mediaItems;
            }
            catch (Exception ex)
            {
                return new List<MediaDto>();
            }
        }

        public async Task<bool> CourseExistsAsync(int courseId)
        {
            return await _context.Courses.AnyAsync(c => c.Id == courseId);
        }
    }
}
