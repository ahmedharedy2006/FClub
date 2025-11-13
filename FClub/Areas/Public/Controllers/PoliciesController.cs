using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Areas.Public.VM;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Public.Controllers
{
    [Area("Public")]
    public class PoliciesController : Controller
    {
        private readonly ISectionService _sectionService;
        private readonly IContactUsService _contactUsService;
        private readonly IAppLocalizer _localizer;
        private readonly ILogger<PoliciesController> _logger;

        public PoliciesController(
            ISectionService sectionService,
            IContactUsService contactUsService,
            IAppLocalizer localizer,
            ILogger<PoliciesController> logger)
        {
            _sectionService = sectionService;
            _contactUsService = contactUsService;
            _localizer = localizer;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Quality()
        {
            return await GetPolicyView(SectionType.QualityPolicy);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Privacy()
        {
            return await GetPolicyView(SectionType.PrivacyPolicy);
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Policies(PoliciesViewModel model)
        {
            return  View(model);
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Terms()
        {
            return await GetPolicyView(SectionType.TermsAndConditions);
        }


        private async Task<IActionResult> GetPolicyView(SectionType sectionType)
        {
            try
            {
                // ✅ جلب فقط القسم الحالي + بيانات التواصل
                var currentSectionTask =await  _sectionService.GetSectionByTypeAsync(sectionType);
                var contactTask = await _contactUsService.GetContactUsAsync();
                var topBarTask = await _contactUsService.GetTopBarInfoAsync();

                // انتظار انتهاء المهام بشكل متوازي

                var viewModel = new PoliciesViewModel // استخدام نفس الـ ViewModel
                {
                   
                    ContactSection = contactTask,
                    TopBarInfo = topBarTask,
                    CurrentSection = currentSectionTask
                };

               
                if (viewModel.ContactSection == null)
                {
                    TempData["Error"] = _localizer["FailedToLoadContactData"];
                    return RedirectToAction("Index", "Home");
                }

                return View("Policies", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading policy page for {SectionType}", sectionType);
                TempData["Error"] = _localizer["FailedToLoadPage"];
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
