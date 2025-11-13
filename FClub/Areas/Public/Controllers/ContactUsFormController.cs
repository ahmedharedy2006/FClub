using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.ContactUsForm;
using FClub.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Public.Controllers
{
    [Area("Public")]
    public class ContactUsFormController : Controller
    {
        private readonly IContactFormService _contactUs;
        public ContactUsFormController(IContactFormService contactUs)
        {
            _contactUs= contactUs;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateContactRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(request);
                }

                var result = await _contactUs.CreateContactAsync(request, cancellationToken);

                if (result)
                {
                    TempData["SuccessMessage"] = "تم إرسال رسالتك بنجاح! سنقوم بالرد عليك في أقرب وقت.";
                    return RedirectToAction(nameof(Index),"ContactUs");
                }
                else
                {
                    TempData["ErrorMessage"] = "عذراً، يوجد رسالة مسبقة بنفس البريد الإلكتروني أو المحتوى.";
                    return RedirectToAction(nameof(Index), "ContactUs");
                }
            }
            catch (OperationCanceledException)
            {
                TempData["WarningMessage"] = "تم إلغاء العملية";
                return View(request);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "حدث خطأ أثناء إرسال الرسالة. يرجى المحاولة مرة أخرى.";
                return View(request);
            }
        }
    }
}
