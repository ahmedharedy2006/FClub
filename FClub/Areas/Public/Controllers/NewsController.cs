using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.Sections;
using FClub.Areas.Public.VM;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Printing;

namespace FClub.Areas.Public.Controllers
{
    [Area("Public")]
    public class NewsController : Controller
    {
        private readonly IContactUsService _contactUsService;
        private readonly INewsService _newsService;
        private readonly IAppLocalizer _localizer;
        public NewsController(IContactUsService contactUsService, INewsService newsService, IAppLocalizer localizer)
        {
            _contactUsService = contactUsService;
            _newsService = newsService;
            _localizer = localizer;
        }
        //public async Task<IActionResult> Index(string? searchTerm = null, int? year = null)
        //{
        //    // جلب الأخبار مع التصفية الأساسية
        //    var newsResult = await _newsService.GetSectionsAsync(
        //        SectionType.News,
        //        searchTerm,
        //        year,
        //        pageNumber: 1,
        //        pageSize: 12,
        //        isActive: true
        //    );

        //    var years = await _newsService.GetAvailableYearsAsync();

        //    var viewModel = new HomeViewModel
        //    {
        //        ContactSection = await _contactUsService.GetContactUsAsync(),
        //        TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
        //        News = new NewsPartialViewModel
        //        {
        //            News = newsResult.Data,
        //            SearchTerm = searchTerm,
        //            SelectedYear = year,
        //            CurrentPage = 1,
        //            PageSize = 12,
        //            AvailableYears = years
        //        }
        //    };

        //    ViewBag.AvailableYears = years;
        //    ViewBag.SearchTerm = searchTerm;
        //    ViewBag.SelectedYear = year;

        //    return View(viewModel);
        //}
        public async Task<IActionResult> Index(string? searchTerm = null, int? year = null, int pageNumber = 1, int pageSize = 12)
        
        {
            try
            {
                // جلب الأخبار مع التصفية الأساسية
                var newsResult = await _newsService.GetSectionsAsync(
                    SectionType.News,
                    searchTerm,
                    year,
                    pageNumber,
                    pageSize,
                    isActive: true
                );

                var years = await _newsService.GetAvailableYearsAsync();

                var viewModel = new NewsPartialViewModel
                {
                    ContactSection = await _contactUsService.GetContactUsAsync(),
                    TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
                    News = newsResult.Data,
                    SearchTerm = searchTerm,
                    SelectedYear = year,
                    CurrentPage = pageNumber,
                    PageSize = pageSize,
                    AvailableYears = years,


                };
               

                ViewBag.AvailableYears = years;
                ViewBag.SearchTerm = searchTerm;
                ViewBag.SelectedYear = year;

                //// التحقق إذا كان الطلب AJAX
                //if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                //{
                //    return PartialView("_GetAllNews", viewModel.News);
                //}

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Log the exception
                var years = await _newsService.GetAvailableYearsAsync();

                //if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                //{
                //    return PartialView("_GetAllNews", new NewsPartialViewModel());
                //}

                var viewModel = new NewsPartialViewModel
                {
                    ContactSection = await _contactUsService.GetContactUsAsync(),
                    TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
                    
                };

                return View(viewModel);
            }
        }
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var newsItem = await _newsService.GetNewsByIdAsync(id);
                if (newsItem == null)
                {
                    TempData["Error"] = _localizer["NewsNotFound"];
                    return RedirectToAction("Index");
                }

                var relatedNews = await _newsService.GetALLLocalizeNews();

                var viewModel = new NewsDetailsViewModel
                {
                    CurrentNews = newsItem,
                    RelatedNews = relatedNews?.Where(n => n.Id != id).Take(3).ToList() ?? new List<SectionDto>(),
                    ContactSection = await _contactUsService.GetContactUsAsync(),
                    TopBarInfo = await _contactUsService.GetTopBarInfoAsync()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = _localizer["FailedToLoadNews"];
                return RedirectToAction("Index");
            }
        }
        //public async Task<IActionResult> GetAllNews(string? searchTerm = null, int? year = null, int pageNumber = 1, int pageSize = 12)
        //{
        //    try
        //    {
        //        var result = await _newsService.GetSectionsAsync(
        //            SectionType.News,
        //            searchTerm,
        //            year,
        //            pageNumber,
        //            pageSize,
        //            isActive: true);

        //        var years = await _newsService.GetAvailableYearsAsync();

        //        var viewModel = new NewsPartialViewModel
        //        {
        //            News = result.Data,
        //            SearchTerm = searchTerm,
        //            SelectedYear = year,
        //            CurrentPage = pageNumber,
        //            PageSize = pageSize,
        //            AvailableYears = years
        //        };

        //        return PartialView("_GetAllNews", viewModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        var years = await _newsService.GetAvailableYearsAsync();

        //        // Log the exception
        //        return PartialView("_GetAllNews", new NewsPartialViewModel());

        //    }
        //}

    }
}
