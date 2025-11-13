using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.ContactUs;
using FClub.Application.Services.Course;
using FClub.Areas.Public.Service;
using FClub.Areas.Public.VM;
using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.Event;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Public.Controllers
{
    [Area("Public")]
    public class EventsController : BaseController // التوريث من BaseController
    {
        private readonly IEventService _eventService;
        private readonly ILogger<EventsController> _logger;
        private readonly ILayoutService _layoutService;

        public EventsController(
            IEventService eventService,
            ILogger<EventsController> logger,
            ILayoutService layoutService) : base(layoutService) // تمرير layoutService للـ base
        {
            _eventService = eventService;
            _logger = logger;
            _layoutService = layoutService;
        }

        // الأحداث التنافسية (Competitions)
        public async Task<IActionResult> Competitions(int pageNumber = 1, int pageSize = 9)
        {
            try
            {
                // الحصول على بيانات الأحداث
                var eventsResult = await _eventService.GetEventsByTypeAsync(
                    EventType.Competition, pageNumber, pageSize);

                // الحصول على بيانات الـ Layout
                var layoutData = await GetLayoutDataAsync();

                var model = new EventsViewModel
                {
                    Events = eventsResult,
                    EventType = EventType.Competition,
                    CurrentPage = pageNumber,
                    PageSize = pageSize,
                    // إضافة بيانات الـ Layout
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading competitions events");
                TempData["Error"] = "Error loading competitions";

                // إرجاع نموذج فارغ مع بيانات الـ Layout
                var layoutData = await GetLayoutDataAsync();
                return View(new EventsViewModel
                {
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                });
            }
        }

        // ورش العمل (Workshops)
        public async Task<IActionResult> Workshops(int pageNumber = 1, int pageSize = 9)
        {
            try
            {
                var eventsResult = await _eventService.GetEventsByTypeAsync(
                    EventType.workshops, pageNumber, pageSize);

                var layoutData = await GetLayoutDataAsync();

                var model = new EventsViewModel
                {
                    Events = eventsResult,
                    EventType = EventType.workshops,
                    CurrentPage = pageNumber,
                    PageSize = pageSize,
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading workshops events");
                TempData["Error"] = "Error loading workshops";

                var layoutData = await GetLayoutDataAsync();
                return View(new EventsViewModel
                {
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                });
            }
        }

        // البحث والتصفية
        //[HttpPost]
        //public async Task<IActionResult> Search(EventSearchModel searchModel)
        //{
        //    try
        //    {
        //        var result = await _eventService.SearchEventsAsync(searchModel);

        //        var layoutData = await GetLayoutDataAsync();

        //        var model = new EventsViewModel
        //        {
        //            Events = result.Data,
        //            SearchModel = searchModel,
        //            CurrentPage = searchModel.PageNumber,
        //            PageSize = searchModel.PageSize,
        //            TopBarInfo = layoutData.TopBarInfo,
        //            ContactSection = layoutData.ContactSection
        //        };

        //        // تحديد الـ View بناءً على نوع الحدث
        //        string viewName = searchModel.EventType switch
        //        {
        //            EventType.Competition => "Competitions",
        //            EventType.workshops => "Workshops",
        //            EventType.Other => "VariousEvents",
        //            _ => "Index"
        //        };

        //        return View(viewName, model);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error searching events");
        //        TempData["Error"] = "Error searching events";
        //        return RedirectToAction(nameof(Index));
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> Search(EventSearchModel searchModel)
        {
            try
            {
                var result = await _eventService.SearchEventsAsync(searchModel);

                var layoutData = await GetLayoutDataAsync();

                var model = new EventsViewModel
                {
                    Events = result.Data,
                    SearchModel = searchModel,
                    CurrentPage = searchModel.PageNumber,
                    PageSize = searchModel.PageSize,
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                };

                // تحديد الـ View بناءً على نوع الحدث
                string viewName = searchModel.EventType switch
                {
                    EventType.Competition => "Competitions",
                    EventType.workshops => "Workshops",
                    EventType.Other => "VariousEvents",
                    _ => "Index"
                };

                return View(viewName, model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching events");
                TempData["Error"] = "Error searching events";
                return RedirectToAction(nameof(Index));
            }
        }

        // باقي الدوال تبقى كما هي مع إضافة بيانات الـ Layout
        // الأحداث الأخرى (Various Events)
        public async Task<IActionResult> VariousEvents(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var eventsResult = await _eventService.GetEventsByTypeAsync(
                    EventType.Other, pageNumber, pageSize);

                var layoutData = await GetLayoutDataAsync();

                var model = new EventsViewModel
                {
                    Events = eventsResult,
                    EventType = EventType.Other,
                    CurrentPage = pageNumber,
                    PageSize = pageSize,
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading various events");
                TempData["Error"] = "Error loading various events";

                var layoutData = await GetLayoutDataAsync();
                return View(new EventsViewModel
                {
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                });
            }
        }
        public async Task<IActionResult> Index()
        {
            try
            {

                var layoutData = await GetLayoutDataAsync();

                var viewModel = new LayoutViewModel
                {
                    ContactSection =  layoutData.ContactSection,
                    TopBarInfo = layoutData.TopBarInfo

                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading courses page");
                //TempData["Error"] = _localizer["FailedToLoadCourses"];
                var layoutData = await GetLayoutDataAsync();

                var emptyViewModel = new LayoutViewModel
                {
                    ContactSection = layoutData.ContactSection, TopBarInfo = layoutData.TopBarInfo

                };
                return View(emptyViewModel);
            }
        }
        // دالة تفاصيل الحدث (محدثة)
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var result = await _eventService.GetEventByIdAsync(id);

                if (result == null)
                {
                    TempData["Error"] = "Event not found";
                    return RedirectToAction(nameof(Index));
                }

                // الحصول على الأحداث السابقة والتالية لنفس النوع
                var previousEvent = await _eventService.GetPreviousEventAsync(id, result.EventType);
                var nextEvent = await _eventService.GetNextEventAsync(id, result.EventType);

                // الحصول على الأحداث المرتبطة
                var relatedEvents = await _eventService.GetRelatedEventsAsync(id, 3);

                // الحصول على بيانات الـ Layout
                var layoutData = await GetLayoutDataAsync();

                var model = new EventDetailsViewModel
                {
                    Event = result,
                    PreviousEvent = previousEvent.Data,
                    NextEvent = nextEvent.Data,
                    RelatedEvents = relatedEvents.Data?.Items?.ToList() ?? new List<EventDto>(),
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading event details for id: {EventId}", id);
                TempData["Error"] = "Error loading event details";

                var layoutData = await GetLayoutDataAsync();
                return View(new EventDetailsViewModel
                {
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                });
            }
        }
        // دمس مساعد معدل
        private async Task<IActionResult> GetEventsByType(EventType eventType, int pageNumber, int pageSize, string viewName)
        {
            try
            {
                var result = await _eventService.GetEventsByTypeAsync(eventType, pageNumber, pageSize);

                var layoutData = await GetLayoutDataAsync();

                var model = new EventsViewModel
                {
                    Events = result,
                    EventType = eventType,
                    CurrentPage = pageNumber,
                    PageSize = pageSize,
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                };

                return View(viewName, model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading events of type: {EventType}", eventType);
                TempData["Error"] = $"Error loading {eventType} events";

                var layoutData = await GetLayoutDataAsync();
                return View(viewName, new EventsViewModel
                {
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                });
            }
        }
    }
}
