////using FClub.Application.Common;
////using FClub.Application.Contracts.Interfaces;
////using FClub.Application.Services.ContactUs;
////using FClub.Areas.Public.VM;
////using FClub.Domain.DTOS.Section;
////using FClub.Domain.Enums;
////using Microsoft.AspNetCore.Mvc;

////namespace FClub.Areas.Public.Controllers
////{
////    [Area("Public")]

////    public class AboutUsController : Controller
////    {
////        private readonly ISectionService _sectionService;
////        private readonly IContactUsService _contactUsService;
////        private IAppLocalizer _localizer;
////        public AboutUsController(ISectionService sectionService, IContactUsService contactUsService, IAppLocalizer localizer)
////        {
////            _sectionService = sectionService;
////            _contactUsService = contactUsService;
////            _localizer = localizer;
////        }
////        public async Task< IActionResult> AboutUs()
////        {
////            var aboutSections = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.AboutUs);
////            var strategySections = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.Strategy_Goals);
////            var directorSections = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.DirectorWord);
////            var viewModel = new AboutUsViewModel
////            {
////                ContactSection = await _contactUsService.GetContactUsAsync(),
////                TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
////                AboutUs = aboutSections.Data??new SectionDto(),
////                DirectorWord=directorSections.Data ?? new SectionDto(),
////                StrategyGoals = strategySections.Data ?? new SectionDto(),

////            };
////            if (viewModel.ContactSection == null)
////            {
////                TempData["Error"] = "فشل في تحميل بيانات التواصل";
////                return RedirectToAction("Index");
////            }
////            return View(viewModel);
////        }
////        [HttpGet]
////        public async Task<IActionResult> DirectorWord()
////        {
////            return await GetSubAboutUsView(SectionType.DirectorWord);
////        }

////        [HttpGet]
////        public async Task<IActionResult> StrategyGoals()
////        {
////            return await GetSubAboutUsView(SectionType.Strategy_Goals);
////        }

////        [HttpGet]
////        public async Task<IActionResult> About()
////        {
////            return await GetSubAboutUsView(SectionType.AboutUs);
////        }

////        private async Task<IActionResult> GetSubAboutUsView(SectionType sectionType)
////        {
////            try
////            {

////                var aboutUsTask = _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.AboutUs);
////                var strategyTask = _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.Strategy_Goals);
////                var directorTask = _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.DirectorWord);
////                var contactTask = _contactUsService.GetContactUsAsync();
////                var topBarTask = _contactUsService.GetTopBarInfoAsync();

////                await Task.WhenAll(aboutUsTask, strategyTask, directorTask, contactTask, topBarTask);

////                var viewModel = new SubAboutUsViewModel
////                {
////                    AboutUs = aboutUsTask.Result.Data ?? new SectionDto(),
////                    StrategyGoals = strategyTask.Result.Data ?? new SectionDto(),
////                    DirectorWord = directorTask.Result.Data ?? new SectionDto(),
////                    ContactSection = contactTask.Result,
////                    TopBarInfo = topBarTask.Result,
////                    CurrentSection = sectionType
////                };

////                if (viewModel.ContactSection == null)
////                {
////                    TempData["Error"] = _localizer["FailedToLoadContactData"];
////                    return RedirectToAction("Index", "Home");
////                }

////                return View("SubAboutUs", viewModel);
////            }
////            catch (Exception ex)
////            {
////                // Log error
////                TempData["Error"] = _localizer["FailedToLoadPage"];
////                return RedirectToAction("Index", "Home");
////            }
////        }

////    }
////}
//using FClub.Application.Common;
//using FClub.Application.Contracts.Interfaces;
//using FClub.Application.Services.ContactUs;
//using FClub.Areas.Public.VM;
//using FClub.Domain.DTOS.Section;
//using FClub.Domain.Enums;
//using Microsoft.AspNetCore.Mvc;

//namespace FClub.Areas.Public.Controllers
//{
//    [Area("Public")]
//    public class AboutUsController : Controller
//    {
//        private readonly ISectionService _sectionService;
//        private readonly IContactUsService _contactUsService;
//        private IAppLocalizer _localizer;

//        public AboutUsController(ISectionService sectionService, IContactUsService contactUsService, IAppLocalizer localizer)
//        {
//            _sectionService = sectionService;
//            _contactUsService = contactUsService;
//            _localizer = localizer;
//        }

//        public async Task<IActionResult> AboutUs()
//        {
//            var aboutSections = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.AboutUs);
//            var strategySections = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.Strategy_Goals);
//            var directorSections = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.DirectorWord);

//            var viewModel = new AboutUsViewModel
//            {
//                ContactSection = await _contactUsService.GetContactUsAsync(),
//                TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
//                AboutUs = aboutSections.Data ?? new SectionDto(),
//                DirectorWord = directorSections.Data ?? new SectionDto(),
//                StrategyGoals = strategySections.Data ?? new SectionDto(),
//            };

//            if (viewModel.ContactSection == null)
//            {
//                TempData["Error"] = "فشل في تحميل بيانات التواصل";
//                return RedirectToAction("Index", "Home");
//            }
//            return View(viewModel);
//        }

//        [HttpGet]
//        public async Task<IActionResult> DirectorWord()
//        {
//            return await GetSubAboutUsView(SectionType.DirectorWord);
//        }

//        [HttpGet]
//        public async Task<IActionResult> StrategyGoals()
//        {
//            return await GetSubAboutUsView(SectionType.Strategy_Goals);
//        }

//        [HttpGet]
//        public async Task<IActionResult> About()
//        {
//            return await GetSubAboutUsView(SectionType.AboutUs);
//        }

//        private async Task<IActionResult> GetSubAboutUsView(SectionType sectionType)
//        {
//            try
//            {
//                var aboutUsTask = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.AboutUs);
//                var strategyTask = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.Strategy_Goals);
//                var directorTask = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.DirectorWord);
//                var contactTask = await  _contactUsService.GetContactUsAsync();
//                var topBarTask = await _contactUsService.GetTopBarInfoAsync();


//                var viewModel = new SubAboutUsViewModel
//                {
//                    AboutUs = aboutUsTask.Data ?? new SectionDto(),
//                    StrategyGoals = strategyTask.Data ?? new SectionDto(),
//                    DirectorWord = directorTask.Data ?? new SectionDto(),
//                    ContactSection = contactTask,
//                    TopBarInfo = topBarTask,
//                    CurrentSection = sectionType
//                };

//                if (viewModel.ContactSection == null)
//                {
//                    TempData["Error"] = _localizer["FailedToLoadContactData"];
//                    return RedirectToAction("Index", "Home");
//                }

//                return View("SubAboutUs", viewModel);
//            }
//            catch (Exception ex)
//            {
//                // Log error
//                TempData["Error"] = _localizer["FailedToLoadPage"];
//                return RedirectToAction("Index", "Home");
//            }
//        }
//    }
//}
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.ContactUs;
using FClub.Areas.Public.Service;
using FClub.Areas.Public.VM;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Public.Controllers
{
    [Area("Public")]
    public class AboutUsController : BaseController
    {
        private readonly ISectionService _sectionService;
        private readonly IContactUsService _contactUsService;
        private IAppLocalizer _localizer;

        public AboutUsController(
            ISectionService sectionService,
            IContactUsService contactUsService,
            IAppLocalizer localizer,
            ILayoutService layoutService) : base(layoutService)
        {
            _sectionService = sectionService;
            _contactUsService = contactUsService;
            _localizer = localizer;
        }

        public async Task<IActionResult> AboutUs()
        {
            try
            {
                var aboutSections = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.AboutUs);
                var strategySections = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.Strategy_Goals);
                var directorSections = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.DirectorWord);

                // الحصول على بيانات الـ Layout
                var layoutData = await GetLayoutDataAsync();

                var viewModel = new AboutUsViewModel
                {
                    AboutUs = aboutSections.Data ?? new SectionDto(),
                    DirectorWord = directorSections.Data ?? new SectionDto(),
                    StrategyGoals = strategySections.Data ?? new SectionDto(),
                    // إضافة بيانات الـ Layout
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = _localizer["FailedToLoadPage"];

                var layoutData = await GetLayoutDataAsync();
                return View(new AboutUsViewModel
                {
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> DirectorWord()
        {
            return await GetSubAboutUsView(SectionType.DirectorWord);
        }

        [HttpGet]

        public async Task<IActionResult> StrategyGoals()
        {
            return await GetSubAboutUsView(SectionType.Strategy_Goals);
        }

        [HttpGet]
        public async Task<IActionResult> About()
        {
            return await GetSubAboutUsView(SectionType.AboutUs);
        }

        private async Task<IActionResult> GetSubAboutUsView(SectionType sectionType)
        {
            try
            {
                var aboutUsTask = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.AboutUs);
                var strategyTask = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.Strategy_Goals);
                var directorTask = await _sectionService.GetSectionByCategoryLocalizedAsync(SectionType.DirectorWord);

                // الحصول على بيانات الـ Layout
                var layoutData = await GetLayoutDataAsync();

                var viewModel = new SubAboutUsViewModel
                {
                    AboutUs = aboutUsTask.Data ?? new SectionDto(),
                    StrategyGoals = strategyTask.Data ?? new SectionDto(),
                    DirectorWord = directorTask.Data ?? new SectionDto(),
                    CurrentSection = sectionType,
                    // إضافة بيانات الـ Layout
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                };

                return View("SubAboutUs", viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = _localizer["FailedToLoadPage"];

                var layoutData = await GetLayoutDataAsync();
                return View("SubAboutUs", new SubAboutUsViewModel
                {
                    CurrentSection = sectionType,
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection
                });
            }
        }
    }
}