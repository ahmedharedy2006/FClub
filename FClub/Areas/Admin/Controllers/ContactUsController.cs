using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.ContactUs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ContactUsController : Controller
    {
        private readonly IContactUsService _contactUsService;
        private readonly IMapper _mapper;
        private readonly IAppLocalizer _localizer;
        private readonly ILogger<ContactUsController> _logger;

        public ContactUsController(
            IContactUsService contactUsService,
            IMapper mapper,
            IAppLocalizer localizer,
            ILogger<ContactUsController> logger)
        {
            _contactUsService = contactUsService;
            _mapper = mapper;
            _localizer = localizer;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Policy = Policies.ContactUs.View)]

        public async Task<IActionResult> Index()
        {
            try
            {
                _logger.LogInformation("Loading contact information for editing");

                var result = await _contactUsService.GetContactUsAsync();

                if (result == null)
                {
                    _logger.LogInformation("No contact information found, showing empty form for creation");
                    // إذا لم توجد بيانات، نعرض نموذج فارغ للإضافة
                    var createDto = new UpdateContactUsDto();
                    ViewBag.IsEdit = false;
                    ViewBag.ContactId = 0;
                    return View(createDto);
                }

                _logger.LogInformation("Contact information found, loading for editing. ID: {ContactId}", result.Id);

                // تحويل إلى Update DTO للعرض
                var updateDto = new UpdateContactUsDto
                {
                    WebsitNameAr = result.WebsitNameAr,
                    WebsitNameEn = result.WebsitNameEn,
                    Email = result.Email,
                    Phone1 = result.Phone1,
                    Phone2 = result.Phone2,
                    AddressAr = result.AddressAr,
                    AddressEn = result.AddressEn,
                    DescriptionEn = result.DescriptionEn,
                    DescriptionAr = result.DescriptionAr,
                    Keywords = result.Keywords,
                    FacebookUrl = result.FacebookUrl,
                    TwitterUrl = result.TwitterUrl,
                    InstagramUrl = result.InstagramUrl,
                    YoutubeUrl = result.YoutubeUrl,
                    TikTokUrl = result.TikTokUrl,
                    LinkedInUrl = result.LinkedInUrl,
                    WorkingHours = result.WorkingHours
                };

                ViewBag.IsEdit = true;
                ViewBag.ContactId = result.Id;

                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contact information for editing");
                TempData["Error"] = _localizer["UnexpectedError"];
                ViewBag.IsEdit = false;
                ViewBag.ContactId = 0;
                return View(new UpdateContactUsDto());
            }
        }

        //[HttpPost]
        //[Authorize(Policy = "settings-edit")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(UpdateContactUsDto createDto)
        //{
        //    try
        //    {
        //        _logger.LogInformation("Attempting to create new contact information");

        //        if (!ModelState.IsValid)
        //        {
        //            var errors = ModelState.Values
        //                .SelectMany(v => v.Errors)
        //                .Select(e => e.ErrorMessage)
        //                .ToList();

        //            _logger.LogWarning("Create contact: Model validation failed. Errors: {Errors}", string.Join(", ", errors));
        //            TempData["Error"] = string.Join(", ", errors);
        //            ViewBag.IsEdit = false;
        //            ViewBag.ContactId = 0;
        //            return View("Index", createDto);
        //        }

        //        // تحويل UpdateContactUsDto إلى CreateContactUsDto
        //        var createContactDto = new CreateContactUsDto
        //        {
        //            WebsitNameAr = createDto.WebsitNameAr,
        //            WebsitNameEn = createDto.WebsitNameEn,
        //            Email = createDto.Email,
        //            Phone1 = createDto.Phone1,
        //            Phone2 = createDto.Phone2,
        //            AddressAr = createDto.AddressAr,
        //            AddressEn = createDto.AddressEn,
        //            Description = createDto.Description,
        //            Keywords = createDto.Keywords,
        //            FacebookUrl = createDto.FacebookUrl,
        //            TwitterUrl = createDto.TwitterUrl,
        //            InstagramUrl = createDto.InstagramUrl,
        //            YoutubeUrl = createDto.YoutubeUrl,
        //            TikTokUrl = createDto.TikTokUrl,
        //            LinkedInUrl = createDto.LinkedInUrl,
        //            WorkingHours = createDto.WorkingHours
        //        };

        //        var result = await _contactUsService.CreateContactUsAsync(createContactDto);

        //        if (result.IsSuccess)
        //        {
        //            _logger.LogInformation("Contact information created successfully. ID: {ContactId}", result.Data?.Id);
        //            TempData["Success"] = result.Message;
        //        }
        //        else
        //        {
        //            _logger.LogWarning("Failed to create contact information: {Message}", result.Message);
        //            TempData["Error"] = result.Message;
        //        }

        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error creating contact information");
        //        TempData["Error"] = _localizer["UnexpectedContactCreationError"];
        //        ViewBag.IsEdit = false;
        //        ViewBag.ContactId = 0;
        //        return View("Index", createDto);
        //    }
        //}

        [HttpPost]
        [Authorize(Policy = Policies.ContactUs.Edit)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, UpdateContactUsDto updateDto)
        {
            try
            {
                _logger.LogInformation("Attempting to update contact information. ID: {ContactId}", id);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    _logger.LogWarning("Update contact: Model validation failed for ID {ContactId}. Errors: {Errors}",
                        id, string.Join(", ", errors));

                    TempData["Error"] = string.Join(", ", errors);
                    ViewBag.IsEdit = true;
                    ViewBag.ContactId = id;
                    return View("Index", updateDto);
                }

                var result = await _contactUsService.UpdateContactUsAsync(id, updateDto);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Contact information updated successfully. ID: {ContactId}", id);
                    TempData["Success"] = result.Message;
                }
                else
                {
                    _logger.LogWarning("Failed to update contact information ID {ContactId}: {Message}", id, result.Message);
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating contact information {ContactId}", id);
                TempData["Error"] = _localizer["UnexpectedContactUpdateError"];
                ViewBag.IsEdit = true;
                ViewBag.ContactId = id;
                return View("Index", updateDto);
            }
        }

        [HttpPost]
        [Authorize(Policy = Policies.ContactUs.Delete)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                _logger.LogInformation("Attempting to delete contact information. ID: {ContactId}", id);

                var result = await _contactUsService.DeleteContactUsAsync(id);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Contact information deleted successfully. ID: {ContactId}", id);
                    TempData["Success"] = result.Message;
                }
                else
                {
                    _logger.LogWarning("Failed to delete contact information ID {ContactId}: {Message}", id, result.Message);
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting contact information {ContactId}", id);
                TempData["Error"] = _localizer["UnexpectedContactDeletionError"];
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details()
        {
            try
            {
                _logger.LogInformation("Loading contact details");

                var result = await _contactUsService.GetContactUsAsync();

                if (result == null)
                {
                    _logger.LogWarning("Contact details not found");
                    TempData["Error"] = _localizer["ContactInformationNotFound"];
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogInformation("Contact details loaded successfully. ID: {ContactId}", result.Id);
                return View(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contact details");
                TempData["Error"] = _localizer["UnexpectedError"];
                return RedirectToAction(nameof(Index));
            }
        }

        //[HttpGet]
        //[Authorize(Policy = "settings-view")]
        //public async Task<IActionResult> SocialMedia()
        //{
        //    try
        //    {
        //        _logger.LogInformation("Loading social media links");

        //        var result = await _contactUsService.GetSocialMediaLinksAsync();

        //        if (!result.Success)
        //        {
        //            _logger.LogWarning("Failed to load social media links: {Message}", result.Message);
        //            TempData["Error"] = result.Message;
        //            return RedirectToAction(nameof(Index));
        //        }

        //        _logger.LogInformation("Social media links loaded successfully");
        //        return View(result.Data);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving social media links");
        //        TempData["Error"] = _localizer["UnexpectedError"];
        //        return RedirectToAction(nameof(Index));
        //    }
        //}

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetContactInfo()
        {
            try
            {
                _logger.LogDebug("API: Getting contact info");

                var result = await _contactUsService.GetLocalizedContactInfoAsync();

                if (result == null)
                {
                    _logger.LogWarning("API: Contact information not found");
                    return NotFound(new { message = "Contact information not found" });
                }

                _logger.LogDebug("API: Contact info retrieved successfully");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error retrieving contact info");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetFullContactInfo()
        {
            try
            {
                _logger.LogDebug("API: Getting full contact info");

                var result = await _contactUsService.GetLocalizedContactUsAsync();

                if (result == null)
                {
                    _logger.LogWarning("API: Full contact information not found");
                    return NotFound(new { message = "Contact information not found" });
                }

                _logger.LogDebug("API: Full contact info retrieved successfully");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error retrieving full contact info");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetContactSummary()
        {
            try
            {
                _logger.LogInformation("Getting contact summary");

                var result = await _contactUsService.GetContactSummaryAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to get contact summary: {Message}", result.Message);
                    return Json(new { success = false, message = result.Message });
                }

                _logger.LogInformation("Contact summary retrieved successfully");
                return Json(new { success = true, data = result.Data });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contact summary");
                return Json(new { success = false, message = _localizer["UnexpectedError"] });
            }
        }
    }
}
