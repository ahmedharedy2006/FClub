using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Areas.Public.Service;
using FClub.Areas.Public.VM;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Enums;
using FClub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Diagnostics;

namespace FClub.Areas.Public.Controllers
{
    [Area("Public")]
    public class HomeController : BaseController
    {
        private readonly IHomeService _homeService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            IHomeService homeService,
            ILogger<HomeController> logger,
            ILayoutService layoutService) : base(layoutService)
        {
            _homeService = homeService;
            _logger = logger;
        }
        public  IActionResult Error()
        {
            return View();
        }
        
        public async Task<IActionResult> Index()
        {
            try
            {
                // الحصول على بيانات الصفحة الرئيسية
                var homeData = await _homeService.GetHomeDataAsync();

                // الحصول على بيانات الـ Layout
                var layoutData = await GetLayoutDataAsync();
                ViewData["HideBreadcrumb"] = "1";
                var model = new HomeViewModell
                {
                    SliderAlbum = homeData.SliderAlbum,
                    LatestCourses = homeData.LatestCourses,
                    LatestEvents = homeData.LatestEvents,
                    LatestNews = homeData.LatestNews,
                    PhotoGallery = homeData.PhotoGallery,
                    AboutUs=homeData.AboutUs,
                    // إضافة بيانات الـ Layout
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading home page");
                TempData["Error"] = "Error loading home page";

                var layoutData = await GetLayoutDataAsync();
                return View(new HomeViewModel
                {
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                });
            }
        }


    }
}
