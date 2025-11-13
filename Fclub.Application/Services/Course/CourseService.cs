using AutoMapper;
using FClub.Application.Common;

//using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;

using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Services.Course
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<CourseService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly IMapper _mapper;

        public CourseService(
            ICourseRepository courseRepository,
            ICurrentUserService currentUserService,
            ILogger<CourseService> logger,
            IAppLocalizer localizer,
            IMapper mapper)
        {
            _courseRepository = courseRepository;
            _currentUserService = currentUserService;
            _logger = logger;
            _localizer = localizer;
            _mapper = mapper;
        }

        public async Task<List<CourseDto>> GetLocalizedCoursesAsync()
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized courses for language: {Language}", currentLang);

                var result = await _courseRepository.GetLocalizedCoursesAsync(currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized courses for language {Language}: {Message}",
                        currentLang, result.Message);
                    return new List<CourseDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} localized courses for language {Language}",
                    result.Data.Count, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized courses");
                return new List<CourseDto>();
            }


        }
          public async Task<List<CourseDto>> GetLatestCoursesAsync(int count)
            {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized courses for language: {Language}", currentLang);

                var result = await _courseRepository.GetLatestCoursesAsync(currentLang, count);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized courses for language {Language}: {Message}",
                        currentLang, result.Message);
                    return new List<CourseDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} localized courses for language {Language}",
                    result.Data.Count, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized courses");
                return new List<CourseDto>();
            }
        }
        public async Task<Domain.DTOS.Filter.PagedResultN<CourseDto?>> GetLocalizedCoursesPagedAsync(
    int pageNumber = 1,
    int pageSize = 6)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized courses for language: {Language}, Page: {Page}, Size: {Size}",
                    currentLang, pageNumber, pageSize);

                var result = await _courseRepository.GetLocalizedCoursesPagedAsync(currentLang, pageNumber, pageSize);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized courses for language {Language}: {Message}",
                        currentLang, result.Message);
                    return new Domain.DTOS.Filter.PagedResultN<CourseDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} localized courses for language {Language}, Page {Page}",
                    result.Data.Items.Count(), currentLang, pageNumber);

                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized courses");
                return new Domain.DTOS.Filter.PagedResultN<CourseDto>();
            }
        }
        public async Task<CourseDto?> GetCourseByIdAsync(int id)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized course by ID: {CourseId} for language: {Language}", id, currentLang);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid course ID: {CourseId}", id);
                    return null;
                }

                var result = await _courseRepository.GetLocalizedCourseByIdAsync(id, currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized course {CourseId} for language {Language}: {Message}",
                        id, currentLang, result.Message);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved localized course {CourseId} for language {Language}", id, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized course by ID");
                return null;
            }
        }

        public async Task<CourseDto?> GetCourseByIdForAdminAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid course ID: {CourseId}", id);
                    return null;
                }

                var result = await _courseRepository.GetCourseByIdAsync(id);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve course {CourseId}: {Message}", id, result.Message);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved course {CourseId}", id);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving course by ID");
                return null;
            }
        }

        public async Task<List<CourseDto>> GetUpcomingCoursesAsync(int daysAhead = 30)
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized upcoming courses for language: {Language}, days ahead: {DaysAhead}",
                    currentLang, daysAhead);

                var result = await _courseRepository.GetLocalizedUpcomingCoursesAsync(currentLang, daysAhead);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized upcoming courses for language {Language}: {Message}",
                        currentLang, result.Message);
                    return new List<CourseDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} localized upcoming courses for language {Language}",
                    result.Data.Count, currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized upcoming courses");
                return new List<CourseDto>();
            }
        }

        public async Task<List<CourseDto>> GetAllCoursesForAdminAsync()
        {
            try
            {
                _logger.LogDebug("Getting all courses for admin (with all translations)");

                var result = await _courseRepository.GetAllCoursesAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve courses for admin: {Message}", result.Message);
                    return new List<CourseDto>();
                }

                _logger.LogInformation("Successfully retrieved {Count} courses for admin", result.Data.Count);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving courses for admin");
                return new List<CourseDto>();
            }
        }
        public async Task<FClub.Domain.DTOS.Filter.PagedResultN<CourseDto>> GetAllCoursesForAdminAsync(
        int pageNumber = 1, int pageSize = 10, string? filter = null)
        {
            try
            {
                _logger.LogDebug("Getting paged courses for admin");

                var result = await _courseRepository.GetAllCoursesPagedAsync(pageNumber, pageSize, filter);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve paged courses for admin: {Message}", result.Message);
                    return new FClub.Domain.DTOS.Filter.PagedResultN<CourseDto>();
                }

                // ✅ إرجاع النتيجة مباشرة
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged courses for admin");
                return new FClub.Domain.DTOS.Filter.PagedResultN<CourseDto>();
            }
        }


        public async Task<RequestResponse<int>> CreateCourseAsync(CreateCourseDto createDto)
        {
            try
            {
                _logger.LogDebug("Creating new course");

                // التحقق من صحة المدخلات
                if (createDto == null)
                {
                    _logger.LogWarning("CreateCourse: Create DTO is null");
                    return RequestResponse<int>.BadRequest(_localizer["CourseDataRequired"]);
                }

                // التحقق من البيانات المطلوبة
                if (createDto.Translations == null || !createDto.Translations.Any())
                {
                    _logger.LogWarning("CreateCourse: Course translations are required");
                    return RequestResponse<int>.BadRequest(_localizer["CourseTranslationsRequired"]);
                }

                // التحقق من تاريخ البداية والنهاية
                if (createDto.StartDate >= createDto.EndDate)
                {
                    _logger.LogWarning("CreateCourse: Start date must be before end date");
                    return RequestResponse<int>.BadRequest(_localizer["CourseStartDateMustBeBeforeEndDate"]);
                }

                // استدعاء Repository لإنشاء الدورة
                var result = await _courseRepository.CreateCourseAsync(createDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("CreateCourse: Failed to create course - {Message}", result.Message);
                    return RequestResponse<int>.Fail(result.Message);
                }

                _logger.LogInformation("CreateCourse: Successfully created course {CourseId}", result.Data.Id);

                return RequestResponse<int>.Ok(
                    result.Data.Id,
                    _localizer["CourseCreatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateCourse: Unexpected error creating course");
                return RequestResponse<int>.InternalServerError(_localizer["UnexpectedCourseCreationError"]);
            }
        }

        public async Task<RequestResponse<bool>> UpdateCourseAsync(int courseId, UpdateCourseDto updateDto)
        {
            try
            {
                _logger.LogDebug("Updating course {CourseId}", courseId);

                // التحقق من صحة المدخلات
                if (courseId <= 0)
                {
                    _logger.LogWarning("UpdateCourse: Invalid course ID {CourseId}", courseId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidCourseId"]);
                }

                if (updateDto == null)
                {
                    _logger.LogWarning("UpdateCourse: Update DTO is null for course {CourseId}", courseId);
                    return RequestResponse<bool>.BadRequest(_localizer["CourseDataRequired"]);
                }

                // التحقق من تاريخ البداية والنهاية
                if (updateDto.StartDate >= updateDto.EndDate)
                {
                    _logger.LogWarning("UpdateCourse: Start date must be before end date for course {CourseId}", courseId);
                    return RequestResponse<bool>.BadRequest(_localizer["CourseStartDateMustBeBeforeEndDate"]);
                }

                // استدعاء Repository للتحديث
                var result = await _courseRepository.UpdateCourseAsync(courseId, updateDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("UpdateCourse: Failed to update course {CourseId} - {Message}", courseId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("UpdateCourse: Successfully updated course {CourseId}", courseId);

                return RequestResponse<bool>.Ok(
                    result.IsSuccess,
                    _localizer["CourseUpdatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateCourse: Unexpected error updating course {CourseId}", courseId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedCourseUpdateError"]);
            }
        }

        public async Task<RequestResponse<bool>> DeleteCourseAsync(int courseId)
        {
            try
            {
                _logger.LogDebug("Deleting course {CourseId}", courseId);

                // التحقق من صحة المدخلات
                if (courseId <= 0)
                {
                    _logger.LogWarning("DeleteCourse: Invalid course ID {CourseId}", courseId);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidCourseId"]);
                }

                // استدعاء Repository للحذف
                var result = await _courseRepository.DeleteCourseAsync(courseId);

                if (!result.IsSuccess)
                {
                    _logger.LogError("DeleteCourse: Failed to delete course {CourseId} - {Message}", courseId, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("DeleteCourse: Successfully deleted course {CourseId}", courseId);
                return RequestResponse<bool>.Ok(
                    true,
                    _localizer["CourseDeletedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteCourse: Unexpected error deleting course {CourseId}", courseId);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedCourseDeletionError"]);
            }
        }

        public async Task<RequestResponse<List<MediaDto>>> AddMultipleMediaToCourseAsync(int courseId, List<CreateMediaDto> mediaDtos)
        {
            try
            {
                _logger.LogDebug("Adding multiple media to course {CourseId}", courseId);

                if (courseId <= 0)
                {
                    _logger.LogWarning("AddMultipleMediaToCourse: Invalid course ID {CourseId}", courseId);
                    return RequestResponse<List<MediaDto>>.BadRequest("معرف الدورة غير صالح");
                }

                if (mediaDtos == null || !mediaDtos.Any())
                {
                    _logger.LogWarning("AddMultipleMediaToCourse: No media data provided");
                    return RequestResponse<List<MediaDto>>.BadRequest("لم يتم تقديم بيانات الوسائط");
                }

                // التحقق من وجود الدورة
                if (!await _courseRepository.CourseExistsAsync(courseId))
                {
                    _logger.LogWarning("AddMultipleMediaToCourse: Course {CourseId} not found", courseId);
                    return RequestResponse<List<MediaDto>>.NotFound("الدورة غير موجودة");
                }

                var result = await _courseRepository.AddMultipleMediaToCourseAsync(courseId, mediaDtos);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("AddMultipleMediaToCourse: Successfully added {Count} media items to course {CourseId}",
                        result.Data.Count, courseId);
                }
                else
                {
                    _logger.LogError("AddMultipleMediaToCourse: Failed to add media to course {CourseId} - {Message}",
                        courseId, result.Message);
                }

                return RequestResponse<List<MediaDto>>.Success(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddMultipleMediaToCourse: Unexpected error adding media to course {CourseId}", courseId);
                return RequestResponse<List<MediaDto>>.InternalServerError("حدث خطأ غير متوقع أثناء إضافة الصور");
            }
        }

        public async Task<RequestResponse<bool>> DeleteMediaFromCourseAsync(int mediaId)
        {
            try
            {
                _logger.LogDebug("Deleting media {MediaId} from course", mediaId);

                if (mediaId <= 0)
                {
                    _logger.LogWarning("DeleteMediaFromCourse: Invalid media ID {MediaId}", mediaId);
                    return RequestResponse<bool>.BadRequest("معرف الوسائط غير صالح");
                }

                var success = await _courseRepository.DeleteMediaFromCourseAsync(mediaId);

                if (!success)
                {
                    _logger.LogWarning("DeleteMediaFromCourse: Media {MediaId} not found", mediaId);
                    return RequestResponse<bool>.NotFound("الوسائط غير موجودة");
                }

                _logger.LogInformation("DeleteMediaFromCourse: Successfully deleted media {MediaId}", mediaId);
                return RequestResponse<bool>.Success(true, "تم حذف الوسائط بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteMediaFromCourse: Unexpected error deleting media {MediaId}", mediaId);
                return RequestResponse<bool>.InternalServerError("حدث خطأ غير متوقع أثناء حذف الوسائط");
            }
        }

        public async Task<RequestResponse<List<MediaDto>>> GetCourseMediaAsync(int courseId)
        {
            try
            {
                _logger.LogDebug("Getting media for course {CourseId}", courseId);

                if (courseId <= 0)
                {
                    _logger.LogWarning("GetCourseMedia: Invalid course ID {CourseId}", courseId);
                    return RequestResponse<List<MediaDto>>.BadRequest("معرف الدورة غير صالح");
                }

                // التحقق من وجود الدورة
                if (!await _courseRepository.CourseExistsAsync(courseId))
                {
                    _logger.LogWarning("GetCourseMedia: Course {CourseId} not found", courseId);
                    return RequestResponse<List<MediaDto>>.NotFound("الدورة غير موجودة");
                }

                var mediaItems = await _courseRepository.GetCourseMediaAsync(courseId);

                _logger.LogDebug("GetCourseMedia: Retrieved {Count} media items for course {CourseId}",
                    mediaItems.Count, courseId);

                return RequestResponse<List<MediaDto>>.Success(mediaItems, "تم جلب الوسائط بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetCourseMedia: Unexpected error getting media for course {CourseId}", courseId);
                return RequestResponse<List<MediaDto>>.InternalServerError("حدث خطأ غير متوقع أثناء جلب الوسائط");
            }
        }
    }
}
