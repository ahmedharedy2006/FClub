using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.ContactUsForm;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ContactFormController : Controller
    {
        private readonly IContactFormService _contactFormService;

        public ContactFormController(IContactFormService contactFormService)
        {
            _contactFormService = contactFormService;
        }

        [HttpGet("contacts")]
        [Authorize(Policy = Policies.ContactUs.View)]

        public async Task<IActionResult> Index(int PageNumber = 1, int pageSize = 5)
        {
            var result = await _contactFormService.GetAllContactsAsync(PageNumber, pageSize);

            if (result.Items == null || !result.Items.Any())
            {
                ViewBag.Message = "No contacts found.";
            }

            return View(result);
        }


        // GET: AdminCp/contact_details/{id}
        [HttpGet("contact_details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var contact = await _contactFormService.GetContactByIdAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            return View(contact.Data??new ContactListResponse());
        }
      
    }
}
