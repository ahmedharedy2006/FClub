using FClub.Application.Contracts.Interfaces;
using FClub.Areas.Public.VM;
using FClub.Domain.DTOS.ContactUs;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Public.Controllers

{
    [Area("Public")]
    public class LocationController : Controller
    {
        private readonly IContactUsService _contactUsService;

        public LocationController(IContactUsService contactUsService)
        {
            _contactUsService = contactUsService;
            
        }
        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                ContactSection = await _contactUsService.GetContactUsAsync(),
                TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
                 
            };
            if (viewModel.ContactSection == null)
            {
                TempData["Error"] = "فشل في تحميل بيانات التواصل";
                return RedirectToAction("Index");
            }


            return View(viewModel);
        }
    }
}
