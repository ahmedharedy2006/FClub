using FClub.Domain.Common;
using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Entities;

namespace FClub.Infrastructure.Repositories
{
    public interface ICourseRepository : IRepository<Course, int>
    {
        // 🟢 إدارة الألبومات (Media Albums)
        Task<MediaAlbum> CreateCourseAlbumAsync(int courseId);
        Task<MediaAlbum?> GetCourseAlbumAsync(int courseId);
        Task<List<Media>> AddMediaToCourseAlbumAsync(int courseId, List<CreateMediaDto> mediaDtos);
        Task<RequestResponse<List<MediaDto>>> AddMultipleMediaToCourseAsync(int courseId, List<CreateMediaDto> mediaDtos);
        Task<bool> DeleteMediaFromCourseAsync(int mediaId);
        Task<List<MediaDto>> GetCourseMediaAsync(int courseId);

        // 🟢 CRUD على الدورات
        Task<RequestResponse<List<CourseDto>>> GetAllCoursesAsync();
        Task<RequestResponse<PagedResultN<CourseDto>>> GetAllCoursesPagedAsync(
        int pageNumber = 1, int pageSize = 10, string? filter = null);
        Task<RequestResponse<CourseDto>> GetCourseByIdAsync(int id);
        Task<RequestResponse<CourseDto>> CreateCourseAsync(CreateCourseDto createDto);
        Task<RequestResponse<CourseDto>> UpdateCourseAsync(int id, UpdateCourseDto updateDto);
        Task<RequestResponse<bool>> DeleteCourseAsync(int id);

        // 🟢 دعم الترجمة (Localization)
        Task<RequestResponse<List<CourseDto>>> GetLocalizedCoursesAsync(string languageCode);
        Task<RequestResponse<CourseDto>> GetLocalizedCourseByIdAsync(int id, string languageCode);
        Task<RequestResponse<List<CourseDto>>> GetLocalizedUpcomingCoursesAsync(string languageCode, int daysAhead = 30);

        // 🟢 الدورات القادمة (Upcoming Courses)
        Task<RequestResponse<List<CourseDto>>> GetUpcomingCoursesAsync(int daysAhead = 30);

        // 🟢 التحقق من وجود دورة
        Task<bool> CourseExistsAsync(int courseId);
        Task<RequestResponse<PagedResultN<CourseDto>>> GetLocalizedCoursesPagedAsync(
    string languageCode,
    int pageNumber = 1,
    int pageSize = 6);
        Task<RequestResponse<List<CourseDto>>> GetLatestCoursesAsync(string languageCode, int count = 6);
    }
}
