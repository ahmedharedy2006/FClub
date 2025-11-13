using FClub.Application.Common;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.News;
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
    public interface INewsService
    {
        /// <summary>
        /// تحديث بيانات قسم الأخبار.
        /// </summary>
        /// <param name="sectionId">رقم القسم</param>
        /// <param name="updateDto">بيانات التحديث</param>
        /// <returns>نتيجة التحديث مع القسم المحدث</returns>
        Task<RequestResponse<Section>> UpdateSectionAsync(int sectionId, UpdateSectionDto updateDto);

        /// <summary>
        /// حذف قسم الأخبار.
        /// </summary>
        /// <param name="sectionId">رقم القسم</param>
        /// <returns>نتيجة العملية (نجاح أو فشل)</returns>
        Task<RequestResponse<bool>> DeleteSectionAsync(int sectionId);

        /// <summary>
        /// جلب جميع الأخبار للوحة التحكم (Admin).
        /// </summary>
        Task<List<SectionDto>> GetALLNewsForAdmin();

        /// <summary>
        /// جلب جميع الأخبار مترجمة حسب لغة المستخدم الحالية.
        /// </summary>
        Task<List<SectionDto>> GetALLLocalizeNews();

        /// <summary>
        /// جلب خبر محدد حسب المعرف (ID).
        /// </summary>
        /// <param name="id">معرف الخبر</param>
        /// <returns>الخبر أو null إن لم يوجد</returns>
        Task<SectionDto?> GetNewsByIdAsync(int id);
        /// <summary>
        ///  انشاء خبر.
        /// </summary>
        /// <returns>نتيجة الخبر مع القسم المحدث</returns>
        Task<RequestResponse<Section>> CreateNewsSectionAsync(CreateNewsDto createDto);
        Task<SectionDto?> GetNewsByIdForAdminAsync(int id);
        //Task<PagedResult<SectionDto>> GetALLNewsForAdmin(int pageNumber = 1, int pageSize = 10, string? filter = null);
        Task<RequestResponse<Domain.DTOS.Filter.PagedResultN<SectionDto>>> GetSectionsAsync(
            SectionType sectionType,
            string? searchTerm = null,
            int? Year = null,
            int pageNumber = 1,
            int pageSize = 12,
            bool? isActive = null);
        Task<List<int>> GetAvailableYearsAsync();
        Task<List<SectionDto>> GetLatestSectionsAsync(int count = 8);
    }
}
