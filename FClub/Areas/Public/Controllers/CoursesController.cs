using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.News;
using FClub.Areas.Public.VM;
using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.Section;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace FClub.Areas.Public.Controllers
{
    [Area("Public")]
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IContactUsService _contactUsService;
        private readonly IAppLocalizer _localizer;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(
            ICourseService courseService,
            IContactUsService contactUsService,
            IAppLocalizer localizer,
            ILogger<CoursesController> logger)
        {
            _courseService = courseService;
            _contactUsService = contactUsService;
            _localizer = localizer;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 6)
        {
            try
            {
                // استدعاء الـ Service Method الجديد الذي يدعم Pagination
                var pagedCourses = await _courseService.GetLocalizedCoursesPagedAsync(pageNumber, pageSize);

                var viewModel = new CoursesViewModel
                {
                    Courses = pagedCourses,
                    ContactSection = await _contactUsService.GetContactUsAsync(),
                    TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),

                 
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading courses page");
                TempData["Error"] = _localizer["FailedToLoadCourses"];

                var emptyViewModel = new CoursesViewModel
                {
                    Courses = new Domain.DTOS.Filter.PagedResultN<CourseDto>(),
                    ContactSection = await _contactUsService.GetContactUsAsync(),
                    TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
             
                };
                return View(emptyViewModel);
            }
        }
        // GET: /Public/Courses/Details/5
        //public async Task<IActionResult> Details(int id)
        //{
        //    try
        //    {
        //        _logger.LogInformation("Loading course details for course ID: {CourseId}", id);

        //        // الحصول على الكورس الحالي
        //        var course = await _courseService.GetCourseByIdAsync(id);
        //        if (course == null)
        //        {
        //            _logger.LogWarning("Course with ID {CourseId} not found", id);
        //            TempData["Error"] = _localizer["CourseNotFound"];
        //            return RedirectToAction(nameof(Index));
        //        }



        //        // الحصول على جميع الكورسات للغة الحالية
        //        var allCoursesResult = await _courseService.GetLocalizedCoursesPagedAsync(1, 1000);

        //        CourseDto previousCourse = null;
        //        CourseDto nextCourse = null;

        //        if ( allCoursesResult?.Items != null)
        //        {
        //            var coursesList = allCoursesResult.Items
        //                .Where(c => c.Id != id) // استبعاد الكورس الحالي
        //                .OrderByDescending(c => c.StartDate)
        //                .ToList();

        //            var currentIndex = coursesList.FindIndex(c => c.Id == id);

        //            if (currentIndex > 0)
        //                previousCourse = coursesList[currentIndex - 1];

        //            if (currentIndex < coursesList.Count - 1 && currentIndex >= 0)
        //                nextCourse = coursesList[currentIndex + 1];
        //        }

        //        // الحصول على بيانات الاتصال والمعلومات الأخرى
        //        var contactSection = await _contactUsService.GetContactUsAsync();
        //        var topBarInfo = await _contactUsService.GetTopBarInfoAsync();

        //        var viewModel = new CourseDetailsViewModel
        //        {
        //            Course = course,
        //            PreviousCourse = previousCourse,
        //            NextCourse = nextCourse,
        //            ContactSection = contactSection,
        //            TopBarInfo = topBarInfo
        //        };

        //        _logger.LogInformation("Successfully loaded course details for course ID: {CourseId}", id);
        //        return View(viewModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading course details page for course ID {CourseId}", id);
        //        TempData["Error"] = _localizer["FailedToLoadCourseDetails"];
        //        return RedirectToAction(nameof(Index));
        //    }
        //}
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                _logger.LogInformation("Loading course details for course ID: {CourseId}", id);

                // الحصول على الكورس الحالي
                var course = await _courseService.GetCourseByIdAsync(id);
                if (course == null)
                {
                    _logger.LogWarning("Course with ID {CourseId} not found", id);
                    TempData["Error"] = _localizer["CourseNotFound"];
                    return RedirectToAction(nameof(Index));
                }

                // الحصول على جميع الكورسات للغة الحالية
                var allCoursesResult = await _courseService.GetLocalizedCoursesPagedAsync(1, 1000);

                CourseDto previousCourse = null;
                CourseDto nextCourse = null;

                if (allCoursesResult?.Items != null)
                {
                    // تضمين الكورس الحالي في القائمة للبحث
                    var coursesList = allCoursesResult.Items
                        .OrderBy(c => c.StartDate) // ترتيب تصاعدي
                        .ToList();

                    var currentIndex = coursesList.FindIndex(c => c.Id == id);

                    if (currentIndex != -1)
                    {
                        // الكورس السابق (الأقدم)
                        if (currentIndex > 0)
                            previousCourse = coursesList[currentIndex - 1];

                        // الكورس التالي (الأحدث)
                        if (currentIndex < coursesList.Count - 1)
                            nextCourse = coursesList[currentIndex + 1];
                    }
                }

                // باقي الكود...
                var contactSection = await _contactUsService.GetContactUsAsync();
                var topBarInfo = await _contactUsService.GetTopBarInfoAsync();

                var viewModel = new CourseDetailsViewModel
                {
                    Course = course,
                    PreviousCourse = previousCourse,
                    NextCourse = nextCourse,
                    ContactSection = contactSection,
                    TopBarInfo = topBarInfo
                };

                _logger.LogInformation("Successfully loaded course details for course ID: {CourseId}", id);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading course details page for course ID {CourseId}", id);
                TempData["Error"] = _localizer["FailedToLoadCourseDetails"];
                return RedirectToAction(nameof(Index));
            }
        }

    }
}
