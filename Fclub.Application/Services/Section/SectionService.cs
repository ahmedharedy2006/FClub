
using AutoMapper;
using FClub.Infrastructure.Repositories;
using global::FClub.Application.Common;
    using global::FClub.Application.Contracts.Interfaces;
    using global::FClub.Domain.DTOS.Section;
    using global::FClub.Domain.Entities;
    using global::FClub.Domain.Enums;
    using global::FClub.Infrastructure.Data;
    using global::FClub.Infrastructure.Identity;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;
    using System.Security.Claims;

    namespace FClub.Application.Services.Sections
    {
    public class SectionService : ISectionService
    {
        private readonly ISectionRepository _sectionRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<SectionService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly IMapper _mapper;

        public SectionService(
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
 
        public async Task<List<SectionDto>> GetSectionsAsync(SectionType sectionType)
        {
            try
            {
            

                var result = await _sectionRepository.GetSectionsAsync(sectionType);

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
        public async Task<List<SectionDto>> GetLocalizedSectionsAsync()
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized sections for language: {Language}", currentLang);

                var result = await _sectionRepository.GetLocalizedSectionsAsync(currentLang);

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

        public async Task<SectionDto?> GetSectionByIdAsync(int id)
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

        public async Task<SectionDto?> GetSectionByTypeAsync(SectionType sectionType)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized section by type: {SectionType} for language: {Language}",
                    sectionType, currentLang);

                var result = await _sectionRepository.GetLocalizedSectionByTypeAsync(sectionType, currentLang);

                if (!result.IsSuccess || result.Data == null)
                {
                    _logger.LogInformation("No localized section found for type: {SectionType} and language: {Language}. This is normal for new installations.",
                        sectionType, currentLang);
                    return null;
                }

                var section = result.Data;
                _logger.LogDebug("Successfully retrieved localized section {SectionId} of type {SectionType} for language {Language}",
                    section.Id, sectionType, currentLang);

                return section;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized section by type: {SectionType}", sectionType);
                return null;
            }
        }
        public async Task<SectionDto?> GetSectionByTypeAdminAsync(SectionType sectionType)
        {
            try
            {
               

                var result = await _sectionRepository.GetSectionByTypeAdminAsync(sectionType);

                if (!result.IsSuccess || result.Data == null)
                {
                    _logger.LogWarning("No localized sections found for type: {SectionType} ",
                        sectionType);
                    return null;
                }

                var section = result.Data;
                _logger.LogDebug("Successfully retrieved localized section {SectionId} of type {SectionType} ",
                    section.Id, sectionType);

                return section;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized section by type: {SectionType}", sectionType);
                return null;
            }
        }
        public async Task<RequestResponse<SectionDto?>> GetSectionByCategoryLocalizedAsync(SectionType category)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized sections by category: {Category} for language: {Language}",
                    category, currentLang);

                var result = await _sectionRepository.GetLocalizedSectionByCategoryAsync(category, currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized sections for category {Category} and language {Language}: {Message}",
                        category, currentLang, result.Message);
                    return RequestResponse<SectionDto?>.Fail(result.Message);
                }

                return RequestResponse<SectionDto?>.Ok(result.Data,
                    _localizer["SectionsRetrievedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized sections by category: {Category}", category);
                return RequestResponse<SectionDto?>.InternalServerError(_localizer["UnexpectedSectionRetrievalError"]);
            }
        }
        
        public async Task<RequestResponse<List<SectionDto>>> GetSectionsByCategoryAsync(SectionType category)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized sections by category: {Category} for language: {Language}",
                    category, currentLang);

                var result = await _sectionRepository.GetLocalizedSectionsByCategoryAsync(category, currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized sections for category {Category} and language {Language}: {Message}",
                        category, currentLang, result.Message);
                    return RequestResponse<List<SectionDto>>.Fail(result.Message);
                }

                _logger.LogInformation("Successfully retrieved {Count} localized sections for category {Category} and language {Language}",
                    result.Data.Count, category, currentLang);
                return RequestResponse<List<SectionDto>>.Ok(
                    result.Data,
                    _localizer["SectionsRetrievedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized sections by category: {Category}", category);
                return RequestResponse<List<SectionDto>>.InternalServerError(_localizer["UnexpectedSectionRetrievalError"]);
            }
        }
        public async Task<RequestResponse<List<SectionDto>>> GetSections2langCategoryAsync(SectionType category)
        {
            try
            {
                //var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                //_logger.LogDebug("Getting localized sections by category: {Category} for language: {Language}",
                //    category, currentLang);

                var result = await _sectionRepository.GetSectionsByCategoryAsync(category);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized sections for category {Category} and language  {Message}",
                        category, result.Message);
                    return RequestResponse<List<SectionDto>>.Fail(result.Message);
                }

                _logger.LogInformation("Successfully retrieved {Count} localized sections for category {Category} ",
                    result.Data.Count, category);
                return RequestResponse<List<SectionDto>>.Ok(
                    result.Data,
                    _localizer["SectionsRetrievedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized sections by category: {Category}", category);
                return RequestResponse<List<SectionDto>>.InternalServerError(_localizer["UnexpectedSectionRetrievalError"]);
            }
        }

        // طرق جديدة للحصول على جميع الترجمات (للاستخدام في الادمن)
        public async Task<List<SectionDto>> GetAllSectionsForAdminAsync()
        {
            try
            {
                _logger.LogDebug("Getting all sections for admin (with all translations)");

                var result = await _sectionRepository.GetAllSectionsAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve sections for admin: {Message}", result.Message);
                    return new List<SectionDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} sections for admin", result.Data.Count);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sections for admin");
                return new List<SectionDto>();
            }
        }
     
      
        public async Task<RequestResponse<Section>> CreateSectionAsync(CreateSectionDto createDto)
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

                // 3. استدعاء Repository لإنشاء القسم
                var result = await _sectionRepository.CreateSectionAsync(createDto);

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

        //// === دوال للزوار (بلغة واحدة) ===
        //public async Task<SectionDto?> GetSectionByTypeAsync(SectionType sectionType)
        //{
        //    try
        //    {
        //        var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        //        _logger.LogDebug("Getting localized section by type: {SectionType} for language: {Language}",
        //            sectionType, currentLang);

        //        var result = await _sectionRepository.GetLocalizedSectionByTypeAsync(sectionType, currentLang);

        //        if (!result.IsSuccess || result.Data == null)
        //        {
        //            _logger.LogWarning("No localized sections found for type: {SectionType} and language: {Language}",
        //                sectionType, currentLang);
        //            return null;
        //        }

        //        return result.Data;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving localized section by type: {SectionType}", sectionType);
        //        return null;
        //    }
        //}

        //// === دوال للإدارة (جميع اللغات) ===
        //public async Task<SectionDto?> GetSectionByTypeAdminAsync(SectionType sectionType)
        //{
        //    try
        //    {
        //        _logger.LogDebug("Getting section by type for admin: {SectionType}", sectionType);

        //        var result = await _sectionRepository.GetSectionByTypeAdminAsync(sectionType);

        //        if (!result.IsSuccess || result.Data == null)
        //        {
        //            _logger.LogWarning("No sections found for type: {SectionType}", sectionType);
        //            return null;
        //        }

        //        return result.Data;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving section by type for admin: {SectionType}", sectionType);
        //        return null;
        //    }
        //}

        // === دالة مساعدة للحصول على القسم بغض النظر عن اللغة (للتحديث) ===
        public async Task<SectionDto?> GetSectionByTypeForUpdateAsync(SectionType sectionType)
        {
            try
            {
                _logger.LogDebug("Getting section by type for update: {SectionType}", sectionType);

                // استخدام دالة الإدارة لأننا نحتاج جميع البيانات للتحديث
                return await GetSectionByTypeAdminAsync(sectionType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving section by type for update: {SectionType}", sectionType);
                return null;
            }
        }
































        // الحصول على قسم الأخبار للإدارة
        public async Task<SectionDto?> GetNewsSectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.News);
        }

        // الحصول على قسم من نحن للإدارة
        public async Task<SectionDto?> GetAboutUsSectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.AboutUs);
        }

        // الحصول على قسم الاستراتيجية للإدارة
        public async Task<SectionDto?> GetStrategyGoalsSectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.Strategy_Goals);
        }

        // الحصول على قسم كلمة المدير للإدارة
        public async Task<SectionDto?> GetDirectorWordSectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.DirectorWord);
        }

        // الحصول على قسم السلايدر للإدارة
        public async Task<SectionDto?> GetSliderSectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.Slider);
        }

        // الحصول على قسم معرض الصور للإدارة
        public async Task<SectionDto?> GetPhotoGallerySectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.PhotoGallery);
        }

        // الحصول على قسم معرض الفيديوهات للإدارة
        public async Task<SectionDto?> GetVideoGallerySectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.VideoGallery);
        }

        // الحصول على قسم الفعاليات للإدارة
        public async Task<SectionDto?> GetEventsSectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.Events);
        }

        // الحصول على قسم سياسة الخصوصية للإدارة
        public async Task<SectionDto?> GetPrivacyPolicySectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.PrivacyPolicy);
        }

        // الحصول على قسم الشروط والأحكام للإدارة
        public async Task<SectionDto?> GetTermsAndConditionsSectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.TermsAndConditions);
        }

        // الحصول على قسم سياسة الجودة للإدارة
        public async Task<SectionDto?> GetQualityPolicySectionAdminAsync()
        {
            return await GetSectionByTypeAdminAsync(SectionType.QualityPolicy);
        }


        // إنشاء قسم الأخبار
        public async Task<RequestResponse<Section>> CreateNewsSectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.News;
            return await CreateSectionAsync(createDto);
        }

        // إنشاء قسم من نحن
        public async Task<RequestResponse<Section>> CreateAboutUsSectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.AboutUs;
            return await CreateSectionAsync(createDto);
        }

        // إنشاء قسم الاستراتيجية
        public async Task<RequestResponse<Section>> CreateStrategyGoalsSectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.Strategy_Goals;
            return await CreateSectionAsync(createDto);
        }

        // إنشاء قسم كلمة المدير
        public async Task<RequestResponse<Section>> CreateDirectorWordSectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.DirectorWord;
            return await CreateSectionAsync(createDto);
        }

        // إنشاء قسم السلايدر
        public async Task<RequestResponse<Section>> CreateSliderSectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.Slider;
            return await CreateSectionAsync(createDto);
        }

        // إنشاء قسم معرض الصور
        public async Task<RequestResponse<Section>> CreatePhotoGallerySectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.PhotoGallery;
            return await CreateSectionAsync(createDto);
        }

        // إنشاء قسم معرض الفيديوهات
        public async Task<RequestResponse<Section>> CreateVideoGallerySectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.VideoGallery;
            return await CreateSectionAsync(createDto);
        }

        // إنشاء قسم الفعاليات
        public async Task<RequestResponse<Section>> CreateEventsSectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.Events;
            return await CreateSectionAsync(createDto);
        }

        // إنشاء قسم سياسة الخصوصية
        public async Task<RequestResponse<Section>> CreatePrivacyPolicySectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.PrivacyPolicy;
            return await CreateSectionAsync(createDto);
        }

        // إنشاء قسم الشروط والأحكام
        public async Task<RequestResponse<Section>> CreateTermsAndConditionsSectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.TermsAndConditions;
            return await CreateSectionAsync(createDto);
        }

        // إنشاء قسم سياسة الجودة
        public async Task<RequestResponse<Section>> CreateQualityPolicySectionAsync(CreateSectionDto createDto)
        {
            createDto.Category = SectionType.QualityPolicy;
            return await CreateSectionAsync(createDto);
        }
        // تحديث قسم الأخبار
        public async Task<RequestResponse<Section>> UpdateNewsSectionAsync(UpdateSectionDto updateDto)
        {
            var newsSection = await GetNewsSectionAdminAsync();
            if (newsSection == null)
                return RequestResponse<Section>.Fail(_localizer["NewsSectionNotFound"]);

            return await UpdateSectionAsync(newsSection.Id, updateDto);
        }

        // تحديث قسم من نحن
        public async Task<RequestResponse<Section>> UpdateAboutUsSectionAsync(UpdateSectionDto updateDto)
        {
            var aboutUsSection = await GetAboutUsSectionAdminAsync();
            if (aboutUsSection == null)
                return RequestResponse<Section>.Fail(_localizer["AboutUsSectionNotFound"]);

            return await UpdateSectionAsync(aboutUsSection.Id, updateDto);
        }

        // تحديث قسم الاستراتيجية
        public async Task<RequestResponse<Section>> UpdateStrategyGoalsSectionAsync(UpdateSectionDto updateDto)
        {
            var strategySection = await GetStrategyGoalsSectionAdminAsync();
            if (strategySection == null)
                return RequestResponse<Section>.Fail(_localizer["StrategySectionNotFound"]);

            return await UpdateSectionAsync(strategySection.Id, updateDto);
        }

        // تحديث قسم كلمة المدير
        public async Task<RequestResponse<Section>> UpdateDirectorWordSectionAsync(UpdateSectionDto updateDto)
        {
            var directorSection = await GetDirectorWordSectionAdminAsync();
            if (directorSection == null)
                return RequestResponse<Section>.Fail(_localizer["DirectorWordSectionNotFound"]);

            return await UpdateSectionAsync(directorSection.Id, updateDto);
        }

        // دوال مشابهة لباقي الأقسام...
        public async Task<RequestResponse<Section>> UpdateSliderSectionAsync(UpdateSectionDto updateDto)
        {
            var sliderSection = await GetSliderSectionAdminAsync();
            if (sliderSection == null)
                return RequestResponse<Section>.Fail(_localizer["SliderSectionNotFound"]);

            return await UpdateSectionAsync(sliderSection.Id, updateDto);
        }

        public async Task<RequestResponse<Section>> UpdatePhotoGallerySectionAsync(UpdateSectionDto updateDto)
        {
            var gallerySection = await GetPhotoGallerySectionAdminAsync();
            if (gallerySection == null)
                return RequestResponse<Section>.Fail(_localizer["PhotoGallerySectionNotFound"]);

            return await UpdateSectionAsync(gallerySection.Id, updateDto);
        }

        public async Task<RequestResponse<Section>> UpdateVideoGallerySectionAsync(UpdateSectionDto updateDto)
        {
            var gallerySection = await GetVideoGallerySectionAdminAsync();
            if (gallerySection == null)
                return RequestResponse<Section>.Fail(_localizer["VideoGallerySectionNotFound"]);

            return await UpdateSectionAsync(gallerySection.Id, updateDto);
        }

        public async Task<RequestResponse<Section>> UpdateEventsSectionAsync(UpdateSectionDto updateDto)
        {
            var eventsSection = await GetEventsSectionAdminAsync();
            if (eventsSection == null)
                return RequestResponse<Section>.Fail(_localizer["EventsSectionNotFound"]);

            return await UpdateSectionAsync(eventsSection.Id, updateDto);
        }

        public async Task<RequestResponse<Section>> UpdatePrivacyPolicySectionAsync(UpdateSectionDto updateDto)
        {
            var privacySection = await GetPrivacyPolicySectionAdminAsync();
            if (privacySection == null)
                return RequestResponse<Section>.Fail(_localizer["PrivacyPolicySectionNotFound"]);

            return await UpdateSectionAsync(privacySection.Id, updateDto);
        }

        public async Task<RequestResponse<Section>> UpdateTermsAndConditionsSectionAsync(UpdateSectionDto updateDto)
        {
            var termsSection = await GetTermsAndConditionsSectionAdminAsync();
            if (termsSection == null)
                return RequestResponse<Section>.Fail(_localizer["TermsAndConditionsSectionNotFound"]);

            return await UpdateSectionAsync(termsSection.Id, updateDto);
        }

        public async Task<RequestResponse<Section>> UpdateQualityPolicySectionAsync(UpdateSectionDto updateDto)
        {
            var qualitySection = await GetQualityPolicySectionAdminAsync();
            if (qualitySection == null)
                return RequestResponse<Section>.Fail(_localizer["QualityPolicySectionNotFound"]);

            return await UpdateSectionAsync(qualitySection.Id, updateDto);
        }
        // حذف قسم الأخبار
        public async Task<RequestResponse<bool>> DeleteNewsSectionAsync()
        {
            var newsSection = await GetNewsSectionAdminAsync();
            if (newsSection == null)
                return RequestResponse<bool>.Fail(_localizer["NewsSectionNotFound"]);

            return await DeleteSectionAsync(newsSection.Id);
        }

        // حذف قسم من نحن
        public async Task<RequestResponse<bool>> DeleteAboutUsSectionAsync()
        {
            var aboutUsSection = await GetAboutUsSectionAdminAsync();
            if (aboutUsSection == null)
                return RequestResponse<bool>.Fail(_localizer["AboutUsSectionNotFound"]);

            return await DeleteSectionAsync(aboutUsSection.Id);
        }

        // دوال مشابهة لباقي الأقسام...
        public async Task<RequestResponse<bool>> DeleteStrategyGoalsSectionAsync()
        {
            var section = await GetStrategyGoalsSectionAdminAsync();
            if (section == null)
                return RequestResponse<bool>.Fail(_localizer["StrategySectionNotFound"]);

            return await DeleteSectionAsync(section.Id);
        }

        public async Task<RequestResponse<bool>> DeleteDirectorWordSectionAsync()
        {
            var section = await GetDirectorWordSectionAdminAsync();
            if (section == null)
                return RequestResponse<bool>.Fail(_localizer["DirectorWordSectionNotFound"]);

            return await DeleteSectionAsync(section.Id);
        }

        // ... دوال مشابهة لباقي الأقسام
        // التحقق من وجود قسم الأخبار
        public async Task<bool> NewsSectionExistsAsync()
        {
            var section = await GetNewsSectionAdminAsync();
            return section != null;
        }

        // التحقق من وجود قسم من نحن
        public async Task<bool> AboutUsSectionExistsAsync()
        {
            var section = await GetAboutUsSectionAdminAsync();
            return section != null;
        }

        // دوال مشابهة لباقي الأقسام...
        public async Task<bool> StrategyGoalsSectionExistsAsync()
        {
            var section = await GetStrategyGoalsSectionAdminAsync();
            return section != null;
        }

        public async Task<bool> DirectorWordSectionExistsAsync()
        {
            var section = await GetDirectorWordSectionAdminAsync();
            return section != null;
        }

        public async Task<bool> SliderSectionExistsAsync()
        {
            var section = await GetSliderSectionAdminAsync();
            return section != null;
        }

        public async Task<bool> PhotoGallerySectionExistsAsync()
        {
            var section = await GetPhotoGallerySectionAdminAsync();
            return section != null;
        }

        public async Task<bool> VideoGallerySectionExistsAsync()
        {
            var section = await GetVideoGallerySectionAdminAsync();
            return section != null;
        }

        public async Task<bool> EventsSectionExistsAsync()
        {
            var section = await GetEventsSectionAdminAsync();
            return section != null;
        }

        public async Task<bool> PrivacyPolicySectionExistsAsync()
        {
            var section = await GetPrivacyPolicySectionAdminAsync();
            return section != null;
        }

        public async Task<bool> TermsAndConditionsSectionExistsAsync()
        {
            var section = await GetTermsAndConditionsSectionAdminAsync();
            return section != null;
        }

        public async Task<bool> QualityPolicySectionExistsAsync()
        {
            var section = await GetQualityPolicySectionAdminAsync();
            return section != null;
        }
    }
}


