using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.Sections;
using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace FClub.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]

    public class StaticPagesController : Controller
    {
        private readonly IContactUsService _contactUsService;
        private readonly ISectionService _sectionService;
        private readonly IAppLocalizer _localizer;
        private readonly ILogger<ContactUsController> _logger;
        public StaticPagesController(IContactUsService contactUsService, IAppLocalizer localizer, ILogger<ContactUsController> logger, ISectionService sectionService)
        {
            _contactUsService = contactUsService;
            _localizer = localizer;
            _logger = logger;
            _sectionService = sectionService;
        }


        [HttpGet]
        [Authorize(Policy = Policies.WebsiteInformation.Edit)]
        public async Task<IActionResult> EditGoogleMap()
        {
            try
            {
                _logger.LogInformation("Loading Google Map edit page for contact {ContactUsId}");

              

                // جلب بيانات الاتصال الحالية
                var contactUsResult = await _contactUsService.GetContactUsAsync();
                if (contactUsResult==null)
                {
                    TempData["Error"] = "فشل في تعديل العنوان";
                    return RedirectToAction("Index");
                }

                var viewModel = new UpdateGoogleMapUrlDto
                {
                    Id = contactUsResult.Id,
                    GoogleMapUrl = contactUsResult.GoogleMapUrl
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Google Map edit page for contact ");
                TempData["Error"] = _localizer["UnexpectedErrorLoadingPage"];
                return RedirectToAction("Index");
            }
        }

        // POST: ContactUs/UpdateGoogleMapUrl
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateGoogleMapUrl(UpdateGoogleMapUrlDto dto)
        {
            try
            {
                _logger.LogInformation("Updating Google Map URL for contact {ContactUsId}", dto.Id);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Model validation failed for contact {ContactUsId}", dto.Id);
                    TempData["Error"] = _localizer["InvalidInputData"];
                    return View("EditGoogleMap", dto);
                }

                var result = await _contactUsService.UpdateGoogleMapUrlAsync(dto.Id, dto);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully updated Google Map URL for contact {ContactUsId}", dto.Id);
                    TempData["Success"] = _localizer["OperationCompletedSuccessfully"]; 
                    return RedirectToAction("EditGoogleMap");
                }
                else
                {
                    _logger.LogWarning("Failed to update Google Map URL for contact {ContactUsId}: {Message}",
                        dto.Id, result.Message);
                    TempData["Error"] = _localizer["InvalidInputData"]; ;
                    return View("EditGoogleMap", dto);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while updating Google Map URL for contact {ContactUsId}", dto.Id);
                TempData["Error"] = _localizer["UnexpectedErrorUpdatingGoogleMapUrl"];
                return View("EditGoogleMap", dto);
            }
        }
        // === دوال العرض للزوار (بلغة واحدة) ===
        [HttpGet]
        [AllowAnonymous]
        [Authorize(Policy = Policies.Section.Edit)]

        public async Task<IActionResult> Quality()
        {
            try
            {
                _logger.LogInformation("Loading Quality Policy page");

                // ✅ استخدام الدالة المترجمة للزوار
                var section = await _sectionService.GetSectionByTypeAsync(SectionType.QualityPolicy);

                if (section == null)
                {
                    _logger.LogWarning("Quality Policy section not found");
                    ViewBag.Message = _localizer["QualityPolicyNotFound"];
                    return View("StaticPage", CreateDefaultSection(SectionType.QualityPolicy));
                }

                _logger.LogDebug("Quality Policy section loaded successfully: {SectionId}", section.Id);
                return View("StaticPage", section);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Quality Policy page");
                ViewBag.Message = _localizer["ErrorLoadingPage"];
                return View("StaticPage", CreateDefaultSection(SectionType.QualityPolicy));
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [Authorize(Policy = Policies.Section.Edit)]

        public async Task<IActionResult> Privacy()
        {
            try
            {
                _logger.LogInformation("Loading Privacy Policy page");

                // ✅ استخدام الدالة المترجمة للزوار
                var section = await _sectionService.GetSectionByTypeAsync(SectionType.PrivacyPolicy);

                if (section == null)
                {
                    _logger.LogWarning("Privacy Policy section not found");
                    ViewBag.Message = _localizer["PrivacyPolicyNotFound"];
                    return View("StaticPage", CreateDefaultSection(SectionType.PrivacyPolicy));
                }

                _logger.LogDebug("Privacy Policy section loaded successfully: {SectionId}", section.Id);
                return View("StaticPage", section);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Privacy Policy page");
                ViewBag.Message = _localizer["ErrorLoadingPage"];
                return View("StaticPage", CreateDefaultSection(SectionType.PrivacyPolicy));
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [Authorize(Policy = Policies.Section.Edit)]

        public async Task<IActionResult> Terms()
        {
            try
            {
                _logger.LogInformation("Loading Terms and Conditions page");

                // ✅ استخدام الدالة المترجمة للزوار
                var section = await _sectionService.GetSectionByTypeAsync(SectionType.TermsAndConditions);

                if (section == null)
                {
                    _logger.LogWarning("Terms and Conditions section not found");
                    ViewBag.Message = _localizer["TermsAndConditionsNotFound"];
                    return View("StaticPage", CreateDefaultSection(SectionType.TermsAndConditions));
                }

                _logger.LogDebug("Terms and Conditions section loaded successfully: {SectionId}", section.Id);
                return View("StaticPage", section);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Terms and Conditions page");
                ViewBag.Message = _localizer["ErrorLoadingPage"];
                return View("StaticPage", CreateDefaultSection(SectionType.TermsAndConditions));
            }
        }

        // === دوال الإدارة (جميع اللغات) ===
        [HttpGet]
        [Authorize(Policy = Policies.Section.Edit)]

        public async Task<IActionResult> Update(string pageName)
        {
            try
            {
                _logger.LogInformation("Loading update page for: {PageName}", pageName);

                if (string.IsNullOrEmpty(pageName))
                {
                    _logger.LogWarning("Page name is required for update");
                    TempData["Error"] = _localizer["PageNameRequired"];
                    return RedirectToAction("Index", "Home");
                }

                SectionType sectionType = GetSectionTypeFromPageName(pageName);

                // ✅ استخدام الدالة الخاصة بالإدارة (جميع اللغات)
                var section = await _sectionService.GetSectionByTypeAdminAsync(sectionType);

                var updateDto = new UpdateSectionDto
                {
                    Category = sectionType,
                    ImageUrl = section?.ImageUrl,
                    Translations = new List<SectionTranslationDto>()
                };

                // ✅ البحث عن الترجمات الموجودة أو إنشاء جديدة
                var enTranslation = section?.Translations?.FirstOrDefault(t => t.LanguageCode == "en");
                var arTranslation = section?.Translations?.FirstOrDefault(t => t.LanguageCode == "ar");

                // ✅ إضافة الترجمة الإنجليزية (دائماً في الفهرس 0)
                updateDto.Translations.Add(new SectionTranslationDto
                {
                    LanguageCode = "en",
                    Title = enTranslation?.Title ?? "",
                    Description = enTranslation?.Description ?? ""
                });

                // ✅ إضافة الترجمة العربية (دائماً في الفهرس 1)
                updateDto.Translations.Add(new SectionTranslationDto
                {
                    LanguageCode = "ar",
                    Title = arTranslation?.Title ?? "",
                    Description = arTranslation?.Description ?? ""
                });

                ViewBag.PageName = pageName;
                ViewBag.PageTitle = GetPageTitle(pageName);

                _logger.LogDebug("Update page loaded successfully for: {PageName}", pageName);
                return View("Update", updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading update page for: {PageName}", pageName);
                TempData["Error"] = _localizer["ErrorLoadingUpdatePage"];
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Section.Edit)]

        public async Task<IActionResult> Update(UpdateSectionDto updateDto, string pageName)
        {
            try
            {
                _logger.LogInformation("Updating page: {PageName}", pageName);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Model validation failed for page: {PageName}", pageName);
                    ViewBag.PageName = pageName;
                    ViewBag.PageTitle = GetPageTitle(pageName);
                    TempData["Error"] = _localizer["InvalidInputData"];
                    return View("Update", updateDto);
                }

                SectionType sectionType = GetSectionTypeFromPageName(pageName);

                // ✅ استخدام الدالة الخاصة بالتحديث (جميع اللغات)
                var existingSection = await _sectionService.GetSectionByTypeForUpdateAsync(sectionType);

                RequestResponse<Section> result;

                if (existingSection != null && existingSection.Id > 0)
                {
                    // تحديث القسم الموجود
                    result = await _sectionService.UpdateSectionAsync(existingSection.Id, updateDto);
                }
                else
                {
                    // إنشاء قسم جديد
                    var createDto = new CreateSectionDto
                    {
                        Category = sectionType,
                        ImageUrl = updateDto.ImageUrl,
                        Translations = updateDto.Translations
                    };
                    var createResult = await _sectionService.CreateSectionAsync(createDto);
                    result = createResult;
                }

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully updated page: {PageName}", pageName);
                    TempData["Success"] = _localizer["PageUpdatedSuccessfully"];
                }
                else
                {
                    _logger.LogWarning("Failed to update page {PageName}: {Message}", pageName, result.Message);
                    TempData["Error"] = _localizer["InvalidInputData"];
                }

                return RedirectToAction("Update", new { pageName = pageName });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating page: {PageName}", pageName);
                TempData["Error"] = _localizer["UnexpectedErrorUpdatingPage"];
                ViewBag.PageName = pageName;
                ViewBag.PageTitle = GetPageTitle(pageName);
                return View("Update", updateDto);
            }
        }

        // === دوال مساعدة ===
        private SectionDto CreateDefaultSection(SectionType sectionType)
        {
            var sectionName = sectionType switch
            {
                SectionType.QualityPolicy => _localizer["QualityPolicy"],
                SectionType.PrivacyPolicy => _localizer["PrivacyPolicy"]  ,
                SectionType.TermsAndConditions => _localizer["TermsAndConditions"],
                _ => _localizer["StaticPage"]
            };

            return new SectionDto
            {
                Translations = new List<SectionTranslationDto>
            {
                new SectionTranslationDto
                {
                    Title = sectionName,
                    Description = _localizer["ContentNotAvailable"],
                    LanguageCode = "en"
                },
                new SectionTranslationDto
                {
                    Title = sectionName,
                    Description = _localizer["ContentNotAvailable"],
                    LanguageCode = "ar"
                }
            }
            };
        }

        private SectionType GetSectionTypeFromPageName(string pageName)
        {
            return pageName.ToLower() switch
            {
                "quality" => SectionType.QualityPolicy,
                "privacy" => SectionType.PrivacyPolicy,
                "terms" => SectionType.TermsAndConditions,
                _ => SectionType.QualityPolicy
            };
        }

        private string GetPageTitle(string pageName)
        {
            return pageName.ToLower() switch
            {
                "quality" => _localizer["QualityPolicy"],
                "privacy" => _localizer["PrivacyPolicy"]   ,
                "terms" => _localizer["TermsAndConditions"],
                _ => _localizer["StaticPage"]
            };
        }
        //// GET: StaticPages/quality
        //[HttpGet]
        //[AllowAnonymous]
        //public async Task<IActionResult> Quality()
        //{
        //    try
        //    {
        //        _logger.LogInformation("Loading Quality Policy page");

        //        var section = await _sectionService.GetSectionByTypeAdminAsync(SectionType.Qualitypolicy);

        //        if (section == null)
        //        {
        //            _logger.LogWarning("Quality Policy section not found");
        //            ViewBag.Message = _localizer["QualityPolicyNotFound"];
        //            return View("StaticPage", new SectionDto
        //            {
        //                Translations = new List<SectionTranslationDto>
        //        {
        //            new SectionTranslationDto
        //            {
        //                Title = _localizer["QualityPolicy"],
        //                Description = _localizer["ContentNotAvailable"],
        //                LanguageCode = "en"
        //            },
        //            new SectionTranslationDto
        //            {
        //                Title = _localizer["QualityPolicy"],
        //                Description = _localizer["ContentNotAvailable"],
        //                LanguageCode = "ar"
        //            }
        //        }
        //            });
        //        }

        //        _logger.LogDebug("Quality Policy section loaded successfully: {SectionId}", section.Id);
        //        return View("StaticPage", section);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading Quality Policy page");
        //        ViewBag.Message = _localizer["ErrorLoadingPage"];
        //        return View("StaticPage", new SectionDto
        //        {
        //            Translations = new List<SectionTranslationDto>
        //    {
        //        new SectionTranslationDto
        //        {
        //            Title = _localizer["QualityPolicy"],
        //            Description = _localizer["ErrorLoadingContent"],
        //            LanguageCode = "en"
        //        },
        //        new SectionTranslationDto
        //        {
        //            Title = _localizer["QualityPolicy"],
        //            Description = _localizer["ErrorLoadingContent"],
        //            LanguageCode = "ar"
        //        }
        //    }
        //        });
        //    }
        //}

        //// GET: StaticPages/privacy
        //[HttpGet]
        //[AllowAnonymous]
        //public async Task<IActionResult> Privacy()
        //{
        //    try
        //    {
        //        _logger.LogInformation("Loading Privacy Policy page");

        //        var section = await _sectionService.GetSectionByTypeAdminAsync(SectionType.PrivacyPolicy);

        //        if (section == null)
        //        {
        //            _logger.LogWarning("Privacy Policy section not found");
        //            ViewBag.Message = _localizer["PrivacyPolicyNotFound"];
        //            return View("StaticPage", new SectionDto
        //            {
        //                Translations = new List<SectionTranslationDto>
        //        {
        //            new SectionTranslationDto
        //            {
        //                Title = _localizer["PrivacyPolicy"],
        //                Description = _localizer["ContentNotAvailable"],
        //                LanguageCode = "en"
        //            },
        //            new SectionTranslationDto
        //            {
        //                Title = _localizer["PrivacyPolicy"],
        //                Description = _localizer["ContentNotAvailable"],
        //                LanguageCode = "ar"
        //            }
        //        }
        //            });
        //        }

        //        _logger.LogDebug("Privacy Policy section loaded successfully: {SectionId}", section.Id);
        //        return View("StaticPage", section);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading Privacy Policy page");
        //        ViewBag.Message = _localizer["ErrorLoadingPage"];
        //        return View("StaticPage", new SectionDto
        //        {
        //            Translations = new List<SectionTranslationDto>
        //    {
        //        new SectionTranslationDto
        //        {
        //            Title = _localizer["PrivacyPolicy"],
        //            Description = _localizer["ErrorLoadingContent"],
        //            LanguageCode = "en"
        //        },
        //        new SectionTranslationDto
        //        {
        //            Title = _localizer["PrivacyPolicy"],
        //            Description = _localizer["ErrorLoadingContent"],
        //            LanguageCode = "ar"
        //        }
        //    }
        //        });
        //    }
        //}

        //// GET: StaticPages/terms
        //[HttpGet]
        //[AllowAnonymous]
        //public async Task<IActionResult> Terms()
        //{
        //    try
        //    {
        //        _logger.LogInformation("Loading Terms and Conditions page");

        //        var section = await _sectionService.GetSectionByTypeAdminAsync(SectionType.TermsAndConditions);

        //        if (section == null)
        //        {
        //            _logger.LogWarning("Terms and Conditions section not found");
        //            ViewBag.Message = _localizer["TermsAndConditionsNotFound"];
        //            return View("StaticPage", new SectionDto
        //            {
        //                Translations = new List<SectionTranslationDto>
        //        {
        //            new SectionTranslationDto
        //            {
        //                Title = _localizer["TermsAndConditions"],
        //                Description = _localizer["ContentNotAvailable"],
        //                LanguageCode = "en"
        //            },
        //            new SectionTranslationDto
        //            {
        //                Title = _localizer["TermsAndConditions"],
        //                Description = _localizer["ContentNotAvailable"],
        //                LanguageCode = "ar"
        //            }
        //        }
        //            });
        //        }

        //        _logger.LogDebug("Terms and Conditions section loaded successfully: {SectionId}", section.Id);
        //        return View("StaticPage", section);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading Terms and Conditions page");
        //        ViewBag.Message = _localizer["ErrorLoadingPage"];
        //        return View("StaticPage", new SectionDto
        //        {
        //            Translations = new List<SectionTranslationDto>
        //    {
        //        new SectionTranslationDto
        //        {
        //            Title = _localizer["TermsAndConditions"],
        //            Description = _localizer["ErrorLoadingContent"],
        //            LanguageCode = "en"
        //        },
        //        new SectionTranslationDto
        //        {
        //            Title = _localizer["TermsAndConditions"],
        //            Description = _localizer["ErrorLoadingContent"],
        //            LanguageCode = "ar"
        //        }
        //    }
        //        });
        //    }
        //}
        //[HttpGet]
        //public async Task<IActionResult> Update(string pageName)
        //{
        //    try
        //    {
        //        _logger.LogInformation("Loading update page for: {PageName}", pageName);

        //        if (string.IsNullOrEmpty(pageName))
        //        {
        //            _logger.LogWarning("Page name is required for update");
        //            TempData["Error"] = _localizer["PageNameRequired"];
        //            return RedirectToAction("Index", "Home");
        //        }

        //        SectionType sectionType = GetSectionTypeFromPageName(pageName);
        //        var section = await _sectionService.GetSectionByTypeAdminAsync(sectionType);

        //        var updateDto = new UpdateSectionDto
        //        {
        //            Category = sectionType,
        //            ImageUrl = section?.ImageUrl,
        //            Translations = new List<SectionTranslationDto>() // تهيئة جديدة
        //        };

        //        // ✅ البحث عن الترجمات الموجودة أو إنشاء جديدة
        //        var enTranslation = section?.Translations?.FirstOrDefault(t => t.LanguageCode == "en");
        //        var arTranslation = section?.Translations?.FirstOrDefault(t => t.LanguageCode == "ar");

        //        // ✅ إضافة الترجمة الإنجليزية (دائماً في الفهرس 0)
        //        updateDto.Translations.Add(new SectionTranslationDto
        //        {
        //            LanguageCode = "en",
        //            Title = enTranslation?.Title ?? "",
        //            Description = enTranslation?.Description ?? ""
        //        });

        //        // ✅ إضافة الترجمة العربية (دائماً في الفهرس 1)
        //        updateDto.Translations.Add(new SectionTranslationDto
        //        {
        //            LanguageCode = "ar",
        //            Title = arTranslation?.Title ?? "",
        //            Description = arTranslation?.Description ?? ""
        //        });

        //        ViewBag.PageName = pageName;
        //        ViewBag.PageTitle = GetPageTitle(pageName);

        //        _logger.LogDebug("Update page loaded successfully for: {PageName}", pageName);
        //        return View("Update", updateDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading update page for: {PageName}", pageName);
        //        TempData["Error"] = _localizer["ErrorLoadingUpdatePage"];
        //        return RedirectToAction("Index", "Home");
        //    }
        //}

        ////[HttpGet]
        //////[Authorize(Roles = "Admin,Editor")]
        ////public async Task<IActionResult> Update(string pageName)
        ////{
        ////    try
        ////    {
        ////        _logger.LogInformation("Loading update page for: {PageName}", pageName);

        ////        if (string.IsNullOrEmpty(pageName))
        ////        {
        ////            _logger.LogWarning("Page name is required for update");
        ////            TempData["Error"] = _localizer["PageNameRequired"];
        ////            return RedirectToAction("Index", "Home");
        ////        }

        ////        SectionType sectionType = GetSectionTypeFromPageName(pageName);
        ////        var section = await _sectionService.GetSectionByTypeAsync(sectionType);

        ////        var updateDto = new UpdateSectionDto
        ////        {
        ////            Category = sectionType,
        ////            ImageUrl = section?.ImageUrl,
        ////            Translations = section?.Translations?.Select(t => new SectionTranslationDto
        ////            {
        ////                LanguageCode = t.LanguageCode,
        ////                Title = t.Title,
        ////                Description = t.Description // تغيير من Content إلى Description
        ////            }).ToList() ?? new List<SectionTranslationDto>()
        ////        };

        ////        // إذا لم يكن هناك ترجمات، ننشئ ترجمات افتراضية
        ////        if (!updateDto.Translations.Any())
        ////        {
        ////            updateDto.Translations = new List<SectionTranslationDto>
        ////    {
        ////        new SectionTranslationDto { LanguageCode = "en", Title = "", Description = "" },
        ////        new SectionTranslationDto { LanguageCode = "ar", Title = "", Description = "" }
        ////    };
        ////        }

        ////        ViewBag.PageName = pageName;
        ////        ViewBag.PageTitle = GetPageTitle(pageName);

        ////        _logger.LogDebug("Update page loaded successfully for: {PageName}", pageName);
        ////        return View("Update", updateDto);
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        _logger.LogError(ex, "Error loading update page for: {PageName}", pageName);
        ////        TempData["Error"] = _localizer["ErrorLoadingUpdatePage"];
        ////        return RedirectToAction("Index", "Home");
        ////    }
        ////}

        //// POST: StaticPages/Update
        //[HttpPost]
        ////[Authorize(Roles = "Admin,Editor")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Update(UpdateSectionDto updateDto, string pageName)
        //{
        //    try
        //    {
        //        _logger.LogInformation("Updating page: {PageName}", pageName);

        //        if (!ModelState.IsValid)
        //        {
        //            _logger.LogWarning("Model validation failed for page: {PageName}", pageName);
        //            ViewBag.PageName = pageName;
        //            ViewBag.PageTitle = GetPageTitle(pageName);
        //            TempData["Error"] = _localizer["InvalidInputData"];
        //            return View("Update", updateDto);
        //        }

        //        // البحث عن القسم الحالي بناءً على النوع
        //        SectionType sectionType = GetSectionTypeFromPageName(pageName);
        //        var existingSection = await _sectionService.GetSectionByTypeAsync(sectionType);

        //        RequestResponse<Section> result;

        //        if (existingSection != null && existingSection.Id > 0)
        //        {
        //            // تحديث القسم الموجود
        //            result = await _sectionService.UpdateSectionAsync(existingSection.Id, updateDto);
        //        }
        //        else
        //        {
        //            // إنشاء قسم جديد
        //            var createDto = new CreateSectionDto
        //            {
        //                Category = sectionType,
        //                ImageUrl = updateDto.ImageUrl,
        //                Translations = updateDto.Translations
        //            };
        //            var createResult = await _sectionService.CreateSectionAsync(createDto);
        //            result = createResult;
        //        }

        //        if (result.IsSuccess)
        //        {
        //            _logger.LogInformation("Successfully updated page: {PageName}", pageName);
        //            TempData["Success"] = _localizer["PageUpdatedSuccessfully"];
        //        }
        //        else
        //        {
        //            _logger.LogWarning("Failed to update page {PageName}: {Message}", pageName, result.Message);
        //            TempData["Error"] = result.Message;
        //        }

        //        return RedirectToAction("Update", new { pageName = pageName });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Unexpected error updating page: {PageName}", pageName);
        //        TempData["Error"] = _localizer["UnexpectedErrorUpdatingPage"];
        //        ViewBag.PageName = pageName;
        //        ViewBag.PageTitle = GetPageTitle(pageName);
        //        return View("Update", updateDto);
        //    }
        //}

        //// Helper Methods
        //private SectionType GetSectionTypeFromPageName(string pageName)
        //{
        //    return pageName.ToLower() switch
        //    {
        //        "quality" => SectionType.Qualitypolicy,
        //        "privacy" => SectionType.PrivacyPolicy,
        //        "terms" => SectionType.TermsAndConditions,
        //        _ => SectionType.Qualitypolicy
        //    };
        //}

        //private string GetPageTitle(string pageName)
        //{
        //    return pageName.ToLower() switch
        //    {
        //        "quality" => _localizer["QualityPolicy"],
        //        "privacy" => _localizer["PrivacyPolicy"],
        //        "terms" => _localizer["TermsAndConditions"],
        //        _ => _localizer["StaticPage"]
        //    };
        //}

    }
}
