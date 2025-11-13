using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.Sections;
using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.News;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using FClub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FClub.Application.Services.News
{
    public class NewsService: INewsService
    {
        private readonly ISectionRepository _sectionRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<SectionService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly IMapper _mapper;

        public NewsService(
            ISectionRepository sectionRepository,
            ICurrentUserService currentUserService,
            ILogger<SectionService> logger,
            IAppLocalizer localizer,
            IMapper mapper)
        {
            _sectionRepository = sectionRepository;
            _currentUserService = currentUserService;
            _logger = logger;
            _localizer = localizer;
            _mapper = mapper;
        }
        public async Task<List<int>> GetAvailableYearsAsync()
        {
            return await _sectionRepository.GetAvailableNewsYearsAsync();
        }
        public async Task<RequestResponse<Section>> UpdateSectionAsync(int sectionId, UpdateSectionDto updateDto)
        {
            try
            {
                _logger.LogDebug("Updating section {SectionId}", sectionId);

                // 1. التحقق من صحة المدخلات
                if (sectionId <= 0)
                {
                    _logger.LogWarning("UpdateSection: Invalid section ID {SectionId}", sectionId);
                    return RequestResponse<Section>.BadRequest(_localizer["InvalidSectionId"]);
                }

                if (updateDto == null)
                {
                    _logger.LogWarning("UpdateSection: Update DTO is null for section {SectionId}", sectionId);
                    return RequestResponse<Section>.BadRequest(_localizer["SectionDataRequired"]);
                }

                // 2. استدعاء Repository للتحديث
                var result = await _sectionRepository.UpdateSectionAsync(sectionId, updateDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("UpdateSection: Failed to update section {SectionId} - {Message}", sectionId, result.Message);
                    return RequestResponse<Section>.Fail(result.Message);
                }

                // 3. الحصول على الكيان المحدث
                var updatedSection = _mapper.Map<Section>(result.Data);
                _logger.LogInformation("UpdateSection: Successfully updated section {SectionId}", sectionId);

                return RequestResponse<Section>.Ok(
                    updatedSection);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateSection: Unexpected error updating section {SectionId}", sectionId);
                return RequestResponse<Section>.InternalServerError(_localizer["UnexpectedSectionUpdateError"]);
            }
        }

        public async Task<RequestResponse<bool>> DeleteSectionAsync(int sectionId)
        {
            try
            {
                _logger.LogDebug("Deleting section {SectionId}", sectionId);

                // 1. التحقق من صحة المدخلات
                if (sectionId <= 0)
                {
                    _logger.LogWarning("DeleteSection: Invalid section ID {SectionId}", sectionId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidSectionId"]);
                }

                // 2. استدعاء Repository للحذف
                var result = await _sectionRepository.DeleteSectionAsync(sectionId);

                if (!result.IsSuccess)
                {
                    _logger.LogError("DeleteSection: Failed to delete section {SectionId} - {Message}", sectionId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("DeleteSection: Successfully deleted section {SectionId}", sectionId);
                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["SectionDeletedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteSection: Unexpected error deleting section {SectionId}", sectionId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedSectionDeletionError"]);
            }
        }

        public async Task<List<SectionDto>> GetALLNewsForAdmin()
        {
            try
            {


                var result = await _sectionRepository.GetSectionsAsync(SectionType.News);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized sections for language : {Message}"
                        , result.Message);
                    return new List<SectionDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} localized sections for language",
                    result.Data.Count);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized sections");
                return new List<SectionDto>();
            }
        }

        // النسخة المحسنة في الـ Repository
        public async Task<RequestResponse<Domain.DTOS.Filter.PagedResultN<SectionDto>>> GetSectionsAsync(
            SectionType sectionType,
            string? searchTerm = null,
            int? Year=null,
            int pageNumber = 1,
            int pageSize = 12,
            bool? isActive = null) // إضافة معامل isActive
        {
            try
            {
                var result = await _sectionRepository.GetSectionsAsync(SectionType.News,searchTerm, Year, pageNumber,pageSize);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized sections for language : {Message}"
                        , result.Message);
                    return RequestResponse<Domain.DTOS.Filter.PagedResultN<SectionDto>>.Fail();
                }

                
                return RequestResponse<Domain.DTOS.Filter.PagedResultN<SectionDto>>.Success(
                    result.Data,
                    $"Sections retrieved successfully. Total: {result.Data.TotalCount}");
            }
            catch (Exception ex)
            {
                return RequestResponse<Domain.DTOS.Filter.PagedResultN<SectionDto>>.InternalServerError(
                    $"Error retrieving sections: {ex.Message}");
            }
        }
        //public async Task<PagedResult<SectionDto>> GetALLNewsForAdmin(int pageNumber = 1, int pageSize = 10, string? filter = null)
        //{
        //    try
        //    {
        //        var result = await _sectionRepository.GetSectionsAsync(SectionType.News,null,null,pageNumber,pageSize);

        //        if (!result.IsSuccess)
        //        {
        //            _logger.LogWarning("Failed to retrieve localized sections: {Message}", result.Message);
        //            return new PagedResult<SectionDto>
        //            {
        //                Items = Enumerable.Empty<SectionDto>(),
        //                TotalCount = 0,
        //                PageNumber = pageNumber,
        //                PageSize = pageSize
        //            };
        //        }

        //        var data = result.Data.AsQueryable();

        //        // تطبيق الفلتر
        //        if (!string.IsNullOrEmpty(filter))
        //        {
        //            if (filter.ToLower() == "active")
        //                data = data.Where(n => n.IsActive);
        //            else if (filter.ToLower() == "inactive")
        //                data = data.Where(n => !n.IsActive);
        //        }

        //        var totalCount = data.Count();

        //        // تطبيق الـ Paging
        //        var pagedData = data
        //            .Skip((pageNumber - 1) * pageSize)
        //            .Take(pageSize)
        //            .ToList();

        //        _logger.LogInformation("Retrieved {Count} news items (page {Page})", pagedData.Count, pageNumber);

        //        return new PagedResult<SectionDto>
        //        {
        //            Items = pagedData,
        //            TotalCount = totalCount,
        //            PageNumber = pageNumber,
        //            PageSize = pageSize
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving news for admin");
        //        return new PagedResult<SectionDto>
        //        {
        //            Items = Enumerable.Empty<SectionDto>(),
        //            TotalCount = 0,
        //            PageNumber = pageNumber,
        //            PageSize = pageSize
        //        };
        //    }
        //}

        public async Task<List<SectionDto>> GetLatestSectionsAsync(int count=8)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized sections for language: {Language}", currentLang);

                var result = await _sectionRepository.GetLatestSectionsAsync(SectionType.News, currentLang,count);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized sections for language {Language}: {Message}",
                        currentLang, result.Message);
                    return new List<SectionDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} localized sections for language {Language}",
                    result.Data.Count, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized sections");
                return new List<SectionDto>();
            }
        }
        
        public async Task<List<SectionDto>> GetALLLocalizeNews()
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized sections for language: {Language}", currentLang);

                var result = await _sectionRepository.GetLocalizedSectionsByCategoryAsync(SectionType.News, currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized sections for language {Language}: {Message}",
                        currentLang, result.Message);
                    return new List<SectionDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} localized sections for language {Language}",
                    result.Data.Count, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized sections");
                return new List<SectionDto>();
            }
        }
        public async Task<SectionDto?> GetNewsByIdAsync(int id)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized section by ID: {SectionId} for language: {Language}", id, currentLang);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid section ID: {SectionId}", id);
                    return null;
                }

                var result = await _sectionRepository.GetLocalizedSectionByIdAsync(id, currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized section {SectionId} for language {Language}: {Message}",
                        id, currentLang, result.Message);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved localized section {SectionId} for language {Language}", id, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized section by ID");
                return null;
            }
        }
        public async Task<SectionDto?> GetNewsByIdForAdminAsync(int id)
        {
            try
            {
                //var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                //_logger.LogDebug("Getting localized section by ID: {SectionId} for language: {Language}", id, currentLang);

                //if (id <= 0)
                //{
                //    _logger.LogWarning("Invalid section ID: {SectionId}", id);
                //    return null;
                //}

                var result = await _sectionRepository.GetSectionByIdAsync(id);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized section {SectionId} : {Message}",
                        id, result.Message);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved localized section {SectionId} ", id );
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized section by ID");
                return null;
            }
        }
        public async Task<RequestResponse<Section>> CreateNewsSectionAsync(CreateNewsDto createDto)
        {
            try
            {
                _logger.LogDebug("Creating new section");

                // 1. التحقق من صحة المدخلات
                if (createDto == null)
                {
                    _logger.LogWarning("CreateSection: Create DTO is null");
                    return RequestResponse<Section>.BadRequest(_localizer["SectionDataRequired"]);
                }

                // 2. التحقق من البيانات المطلوبة
                if (createDto.Translations == null || !createDto.Translations.Any())
                {
                    _logger.LogWarning("CreateSection: Section translations are required");
                    return RequestResponse<Section>.BadRequest(_localizer["SectionTranslationsRequired"]);
                }
                createDto.Category=SectionType.News;
                // 3. استدعاء Repository لإنشاء القسم
                var result = await _sectionRepository.CreateNewsSectionAsync(createDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("CreateSection: Failed to create section - {Message}", result.Message);
                    return RequestResponse<Section>.Fail(result.Message);
                }

                // 4. الحصول على الكيان الكامل بعد الإنشاء
                var sectionEntity = _mapper.Map<Section>(result.Data);
                _logger.LogInformation("CreateSection: Successfully created section {SectionId}", sectionEntity.Id);

                return RequestResponse<Section>.Ok(
                    sectionEntity,
                    _localizer["SectionCreatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateSection: Unexpected error creating section");
                return RequestResponse<Section>.InternalServerError(_localizer["UnexpectedSectionCreationError"]);
            }
        }


    }
}
