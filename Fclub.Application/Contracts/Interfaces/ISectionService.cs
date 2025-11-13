using FClub.Application.Common;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    public interface ISectionService
    {
        Task<List<SectionDto>> GetLocalizedSectionsAsync();
        Task<SectionDto?> GetSectionByIdAsync(int id);
        Task<SectionDto?> GetSectionByTypeAsync(SectionType sectionType);
        Task<RequestResponse<List<SectionDto>>> GetSections2langCategoryAsync(SectionType category);
        Task<RequestResponse<List<SectionDto>>> GetSectionsByCategoryAsync(SectionType category);
        Task<List<SectionDto>> GetAllSectionsForAdminAsync();
        Task<RequestResponse<Section>> CreateSectionAsync(CreateSectionDto createDto);
        Task<RequestResponse<Section>> UpdateSectionAsync(int sectionId, UpdateSectionDto updateDto);
        Task<RequestResponse<bool>> DeleteSectionAsync(int sectionId);
        Task<SectionDto?> GetSectionByTypeAdminAsync(SectionType sectionType);
        Task<SectionDto?> GetSectionByTypeForUpdateAsync(SectionType sectionType);
        Task<List<SectionDto>> GetSectionsAsync(SectionType sectionType);
        Task<RequestResponse<SectionDto?>> GetSectionByCategoryLocalizedAsync(SectionType category);
    }

    //public interface ISectionService
    //{
    //    // الدوال الأساسية الموجودة
    //    Task<List<SectionDto>> GetLocalizedSectionsAsync();
    //    Task<SectionDto?> GetSectionByIdAsync(int id);
    //    Task<SectionDto?> GetSectionByTypeAsync(SectionType sectionType);
    //    Task<SectionDto?> GetSectionByTypeAdminAsync(SectionType sectionType);
    //    Task<RequestResponse<List<SectionDto>>> GetSectionsByCategoryAsync(SectionType category);
    //    Task<RequestResponse<List<SectionDto>>> GetSections2langCategoryAsync(SectionType category);
    //    Task<List<SectionDto>> GetAllSectionsForAdminAsync();
    //    Task<RequestResponse<Section>> CreateSectionAsync(CreateSectionDto createDto);
    //    Task<RequestResponse<Section>> UpdateSectionAsync(int sectionId, UpdateSectionDto updateDto);
    //    Task<RequestResponse<bool>> DeleteSectionAsync(int sectionId);
    //    Task<SectionDto?> GetSectionByTypeForUpdateAsync(SectionType sectionType);

    //    // ========== دوال الحصول على الأقسام للزوار (بلغة واحدة) ==========

    //    /// <summary>
    //    /// الحصول على قسم الأخبار للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetNewsSectionAsync();

    //    /// <summary>
    //    /// الحصول على قسم من نحن للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetAboutUsSectionAsync();

    //    /// <summary>
    //    /// الحصول على قسم الاستراتيجية للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetStrategyGoalsSectionAsync();

    //    /// <summary>
    //    /// الحصول على قسم كلمة المدير للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetDirectorWordSectionAsync();

    //    /// <summary>
    //    /// الحصول على قسم السلايدر للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetSliderSectionAsync();

    //    /// <summary>
    //    /// الحصول على قسم معرض الصور للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetPhotoGallerySectionAsync();

    //    /// <summary>
    //    /// الحصول على قسم معرض الفيديوهات للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetVideoGallerySectionAsync();

    //    /// <summary>
    //    /// الحصول على قسم الفعاليات للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetEventsSectionAsync();

    //    /// <summary>
    //    /// الحصول على قسم سياسة الخصوصية للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetPrivacyPolicySectionAsync();

    //    /// <summary>
    //    /// الحصول على قسم الشروط والأحكام للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetTermsAndConditionsSectionAsync();

    //    /// <summary>
    //    /// الحصول على قسم سياسة الجودة للزوار
    //    /// </summary>
    //    Task<SectionDto?> GetQualityPolicySectionAsync();

    //    // ========== دوال الحصول على الأقسام للإدارة (جميع اللغات) ==========

    //    /// <summary>
    //    /// الحصول على قسم الأخبار للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetNewsSectionAdminAsync();

    //    /// <summary>
    //    /// الحصول على قسم من نحن للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetAboutUsSectionAdminAsync();

    //    /// <summary>
    //    /// الحصول على قسم الاستراتيجية للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetStrategyGoalsSectionAdminAsync();

    //    /// <summary>
    //    /// الحصول على قسم كلمة المدير للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetDirectorWordSectionAdminAsync();

    //    /// <summary>
    //    /// الحصول على قسم السلايدر للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetSliderSectionAdminAsync();

    //    /// <summary>
    //    /// الحصول على قسم معرض الصور للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetPhotoGallerySectionAdminAsync();

    //    /// <summary>
    //    /// الحصول على قسم معرض الفيديوهات للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetVideoGallerySectionAdminAsync();

    //    /// <summary>
    //    /// الحصول على قسم الفعاليات للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetEventsSectionAdminAsync();

    //    /// <summary>
    //    /// الحصول على قسم سياسة الخصوصية للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetPrivacyPolicySectionAdminAsync();

    //    /// <summary>
    //    /// الحصول على قسم الشروط والأحكام للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetTermsAndConditionsSectionAdminAsync();

    //    /// <summary>
    //    /// الحصول على قسم سياسة الجودة للإدارة
    //    /// </summary>
    //    Task<SectionDto?> GetQualityPolicySectionAdminAsync();

    //    // ========== دوال الإنشاء للأقسام حسب النوع ==========

    //    /// <summary>
    //    /// إنشاء قسم الأخبار
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreateNewsSectionAsync(CreateSectionDto createDto);

    //    /// <summary>
    //    /// إنشاء قسم من نحن
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreateAboutUsSectionAsync(CreateSectionDto createDto);

    //    /// <summary>
    //    /// إنشاء قسم الاستراتيجية
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreateStrategyGoalsSectionAsync(CreateSectionDto createDto);

    //    /// <summary>
    //    /// إنشاء قسم كلمة المدير
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreateDirectorWordSectionAsync(CreateSectionDto createDto);

    //    /// <summary>
    //    /// إنشاء قسم السلايدر
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreateSliderSectionAsync(CreateSectionDto createDto);

    //    /// <summary>
    //    /// إنشاء قسم معرض الصور
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreatePhotoGallerySectionAsync(CreateSectionDto createDto);

    //    /// <summary>
    //    /// إنشاء قسم معرض الفيديوهات
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreateVideoGallerySectionAsync(CreateSectionDto createDto);

    //    /// <summary>
    //    /// إنشاء قسم الفعاليات
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreateEventsSectionAsync(CreateSectionDto createDto);

    //    /// <summary>
    //    /// إنشاء قسم سياسة الخصوصية
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreatePrivacyPolicySectionAsync(CreateSectionDto createDto);

    //    /// <summary>
    //    /// إنشاء قسم الشروط والأحكام
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreateTermsAndConditionsSectionAsync(CreateSectionDto createDto);

    //    /// <summary>
    //    /// إنشاء قسم سياسة الجودة
    //    /// </summary>
    //    Task<RequestResponse<Section>> CreateQualityPolicySectionAsync(CreateSectionDto createDto);

    //    // ========== دوال التحديث للأقسام حسب النوع ==========

    //    /// <summary>
    //    /// تحديث قسم الأخبار
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdateNewsSectionAsync(UpdateSectionDto updateDto);

    //    /// <summary>
    //    /// تحديث قسم من نحن
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdateAboutUsSectionAsync(UpdateSectionDto updateDto);

    //    /// <summary>
    //    /// تحديث قسم الاستراتيجية
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdateStrategyGoalsSectionAsync(UpdateSectionDto updateDto);

    //    /// <summary>
    //    /// تحديث قسم كلمة المدير
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdateDirectorWordSectionAsync(UpdateSectionDto updateDto);

    //    /// <summary>
    //    /// تحديث قسم السلايدر
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdateSliderSectionAsync(UpdateSectionDto updateDto);

    //    /// <summary>
    //    /// تحديث قسم معرض الصور
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdatePhotoGallerySectionAsync(UpdateSectionDto updateDto);

    //    /// <summary>
    //    /// تحديث قسم معرض الفيديوهات
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdateVideoGallerySectionAsync(UpdateSectionDto updateDto);

    //    /// <summary>
    //    /// تحديث قسم الفعاليات
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdateEventsSectionAsync(UpdateSectionDto updateDto);

    //    /// <summary>
    //    /// تحديث قسم سياسة الخصوصية
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdatePrivacyPolicySectionAsync(UpdateSectionDto updateDto);

    //    /// <summary>
    //    /// تحديث قسم الشروط والأحكام
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdateTermsAndConditionsSectionAsync(UpdateSectionDto updateDto);

    //    /// <summary>
    //    /// تحديث قسم سياسة الجودة
    //    /// </summary>
    //    Task<RequestResponse<Section>> UpdateQualityPolicySectionAsync(UpdateSectionDto updateDto);

    //    // ========== دوال الحذف للأقسام حسب النوع ==========

    //    /// <summary>
    //    /// حذف قسم الأخبار
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeleteNewsSectionAsync();

    //    /// <summary>
    //    /// حذف قسم من نحن
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeleteAboutUsSectionAsync();

    //    /// <summary>
    //    /// حذف قسم الاستراتيجية
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeleteStrategyGoalsSectionAsync();

    //    /// <summary>
    //    /// حذف قسم كلمة المدير
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeleteDirectorWordSectionAsync();

    //    /// <summary>
    //    /// حذف قسم السلايدر
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeleteSliderSectionAsync();

    //    /// <summary>
    //    /// حذف قسم معرض الصور
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeletePhotoGallerySectionAsync();

    //    /// <summary>
    //    /// حذف قسم معرض الفيديوهات
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeleteVideoGallerySectionAsync();

    //    /// <summary>
    //    /// حذف قسم الفعاليات
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeleteEventsSectionAsync();

    //    /// <summary>
    //    /// حذف قسم سياسة الخصوصية
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeletePrivacyPolicySectionAsync();

    //    /// <summary>
    //    /// حذف قسم الشروط والأحكام
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeleteTermsAndConditionsSectionAsync();

    //    /// <summary>
    //    /// حذف قسم سياسة الجودة
    //    /// </summary>
    //    Task<RequestResponse<bool>> DeleteQualityPolicySectionAsync();

    //    // ========== دوال التحقق من وجود الأقسام ==========

    //    /// <summary>
    //    /// التحقق من وجود قسم الأخبار
    //    /// </summary>
    //    Task<bool> NewsSectionExistsAsync();

    //    /// <summary>
    //    /// التحقق من وجود قسم من نحن
    //    /// </summary>
    //    Task<bool> AboutUsSectionExistsAsync();

    //    /// <summary>
    //    /// التحقق من وجود قسم الاستراتيجية
    //    /// </summary>
    //    Task<bool> StrategyGoalsSectionExistsAsync();

    //    /// <summary>
    //    /// التحقق من وجود قسم كلمة المدير
    //    /// </summary>
    //    Task<bool> DirectorWordSectionExistsAsync();

    //    /// <summary>
    //    /// التحقق من وجود قسم السلايدر
    //    /// </summary>
    //    Task<bool> SliderSectionExistsAsync();

    //    /// <summary>
    //    /// التحقق من وجود قسم معرض الصور
    //    /// </summary>
    //    Task<bool> PhotoGallerySectionExistsAsync();

    //    /// <summary>
    //    /// التحقق من وجود قسم معرض الفيديوهات
    //    /// </summary>
    //    Task<bool> VideoGallerySectionExistsAsync();

    //    /// <summary>
    //    /// التحقق من وجود قسم الفعاليات
    //    /// </summary>
    //    Task<bool> EventsSectionExistsAsync();

    //    /// <summary>
    //    /// التحقق من وجود قسم سياسة الخصوصية
    //    /// </summary>
    //    Task<bool> PrivacyPolicySectionExistsAsync();

    //    /// <summary>
    //    /// التحقق من وجود قسم الشروط والأحكام
    //    /// </summary>
    //    Task<bool> TermsAndConditionsSectionExistsAsync();

    //    /// <summary>
    //    /// التحقق من وجود قسم سياسة الجودة
    //    /// </summary>
    //    Task<bool> QualityPolicySectionExistsAsync();
    //}

}
