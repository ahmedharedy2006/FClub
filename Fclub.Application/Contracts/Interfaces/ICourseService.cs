using FClub.Application.Common;
using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.MediaCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    public interface ICourseService
    {
        Task<FClub.Domain.DTOS.Filter.PagedResultN<CourseDto>> GetAllCoursesForAdminAsync(
                int pageNumber = 1, int pageSize = 10, string? filter = null);
        Task<List<CourseDto>> GetLocalizedCoursesAsync();
        Task<CourseDto?> GetCourseByIdAsync(int id);
        Task<CourseDto?> GetCourseByIdForAdminAsync(int id);
        Task<List<CourseDto>> GetUpcomingCoursesAsync(int daysAhead = 30);
        Task<List<CourseDto>> GetAllCoursesForAdminAsync();
        Task<RequestResponse<int>> CreateCourseAsync(CreateCourseDto createDto);
        Task<RequestResponse<bool>> UpdateCourseAsync(int courseId, UpdateCourseDto updateDto);
        Task<RequestResponse<bool>> DeleteCourseAsync(int courseId);
        Task<RequestResponse<List<MediaDto>>> AddMultipleMediaToCourseAsync(int courseId, List<CreateMediaDto> mediaDtos);
        Task<RequestResponse<bool>> DeleteMediaFromCourseAsync(int mediaId);
        Task<RequestResponse<List<MediaDto>>> GetCourseMediaAsync(int courseId);
        Task<Domain.DTOS.Filter.PagedResultN<CourseDto?>> GetLocalizedCoursesPagedAsync(
            int pageNumber = 1,
            int pageSize = 6);
        Task<List<CourseDto>> GetLatestCoursesAsync(int count);
    }
}
