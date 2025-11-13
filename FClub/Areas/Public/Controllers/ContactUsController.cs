using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.ContactUsForm;
using FClub.Areas.Public.Service;
using FClub.Areas.Public.VM;
using FClub.Domain.DTOS.ContactUsForm;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Public.Controllers
{
    [Area("Public")]
    public class ContactUsController : BaseController
    {

        public ContactUsController(
            ILayoutService layoutService) : base(layoutService)
        {
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // الحصول على بيانات الـ Layout
                var layoutData = await GetLayoutDataAsync();

                var viewModel = new ContactUsViewModel
                {
                    ContactSection = layoutData.ContactSection,
                    TopBarInfo = layoutData.TopBarInfo
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "فشل في تحميل بيانات التواصل";

                var layoutData = await GetLayoutDataAsync();
                return View(new ContactUsViewModel
                {
                    ContactSection = layoutData.ContactSection,
                    TopBarInfo = layoutData.TopBarInfo
                });
            }
        }
    }
}