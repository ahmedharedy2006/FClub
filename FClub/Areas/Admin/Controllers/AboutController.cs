//using FClub.Application.Common;
//using FClub.Application.Contracts.Interfaces;
//using FClub.Domain.DTOS.Section;
//using FClub.Domain.Entities;
//using FClub.Domain.Enums;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Localization;

//namespace FClub.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    [Authorize]

//    public class AboutController : Controller
//    {
//        private readonly ISectionService _sectionService;
//        private readonly IStringLocalizer<AboutController> _localizer;
//        private readonly ILogger<AboutController> _logger;

//        public AboutController(
//            ISectionService sectionService,
//            IStringLocalizer<AboutController> localizer,
//            ILogger<AboutController> logger)
//        {
//            _sectionService = sectionService;
//            _localizer = localizer;
//            _logger = logger;
//        }

//        // === دوال العرض للزوار (بلغة واحدة) ===
//        [HttpGet]
//        [AllowAnonymous]
//        public async Task<IActionResult> AboutUs()
//        {
//            try
//            {
//                _logger.LogInformation("Loading About Us page");

//                // ✅ استخدام الدالة المترجمة للزوار
//                var section = await _sectionService.GetSectionByTypeAsync(SectionType.AboutUs);

//                if (section == null)
//                {
//                    _logger.LogWarning("About Us section not found");
//                    ViewBag.Message = "AboutUsNotFound";
//                    return View("AboutPage", CreateDefaultSection(SectionType.AboutUs));
//                }

//                _logger.LogDebug("About Us section loaded successfully: {SectionId}", section.Id);
//                return View("AboutPage", section);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error loading About Us page");
//                ViewBag.Message = "ErrorLoadingPage";
//                return View("AboutPage", CreateDefaultSection(SectionType.AboutUs));
//            }
//        }

//        [HttpGet]
//        [AllowAnonymous]
//        public async Task<IActionResult> Strategy()
//        {
//            try
//            {
//                _logger.LogInformation("Loading Strategy & Goals page");

//                // ✅ استخدام الدالة المترجمة للزوار
//                var section = await _sectionService.GetSectionByTypeAsync(SectionType.Strategy_Goals);

//                if (section == null)
//                {
//                    _logger.LogWarning("Strategy & Goals section not found");
//                    ViewBag.Message = "StrategyGoalsNotFound";
//                    return View("AboutPage", CreateDefaultSection(SectionType.Strategy_Goals));
//                }

//                _logger.LogDebug("Strategy & Goals section loaded successfully: {SectionId}", section.Id);
//                return View("AboutPage", section);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error loading Strategy & Goals page");
//                ViewBag.Message = "ErrorLoadingPage";
//                return View("AboutPage", CreateDefaultSection(SectionType.Strategy_Goals));
//            }
//        }

//        [HttpGet]
//        [AllowAnonymous]
//        public async Task<IActionResult> DirectorWord()
//        {
//            try
//            {
//                _logger.LogInformation("Loading Director Word page");

//                // ✅ استخدام الدالة المترجمة للزوار
//                var section = await _sectionService.GetSectionByTypeAsync(SectionType.DirectorWord);

//                if (section == null)
//                {
//                    _logger.LogWarning("Director Word section not found");
//                    ViewBag.Message = "DirectorWordNotFound";
//                    return View("AboutPage", CreateDefaultSection(SectionType.DirectorWord));
//                }

//                _logger.LogDebug("Director Word section loaded successfully: {SectionId}", section.Id);
//                return View("AboutPage", section);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error loading Director Word page");
//                ViewBag.Message = "ErrorLoadingPage";
//                return View("AboutPage", CreateDefaultSection(SectionType.DirectorWord));
//            }
//        }

//        //// === دوال الإدارة (جميع اللغات) ===
//        //[HttpGet]
//        //public async Task<IActionResult> Edit(string pageName)
//        //{
//        //    try
//        //    {
//        //        _logger.LogInformation("Loading update page for: {PageName}", pageName);

//        //        if (string.IsNullOrEmpty(pageName))
//        //        {
//        //            _logger.LogWarning("Page name is required for update");
//        //            TempData["Error"] = "PageNameRequired";
//        //            return RedirectToAction("Index", "Home");
//        //        }

//        //        SectionType sectionType = GetSectionTypeFromPageName(pageName);

//        //        // ✅ استخدام الدالة الخاصة بالإدارة (جميع اللغات)
//        //        var section = await _sectionService.GetSectionByTypeAdminAsync(sectionType);

//        //        var updateDto = new UpdateSectionDto
//        //        {
//        //            Category = sectionType,
//        //            ImageUrl = section?.ImageUrl,
//        //            Translations = new List<SectionTranslationDto>()
//        //        };

//        //        // ✅ البحث عن الترجمات الموجودة أو إنشاء جديدة
//        //        var enTranslation = section?.Translations?.FirstOrDefault(t => t.LanguageCode == "en");
//        //        var arTranslation = section?.Translations?.FirstOrDefault(t => t.LanguageCode == "ar");

//        //        // ✅ إضافة الترجمة الإنجليزية (دائماً في الفهرس 0)
//        //        updateDto.Translations.Add(new SectionTranslationDto
//        //        {
//        //            LanguageCode = "en",
//        //            Title = enTranslation?.Title ?? "",
//        //            Description = enTranslation?.Description ?? ""
//        //        });

//        //        // ✅ إضافة الترجمة العربية (دائماً في الفهرس 1)
//        //        updateDto.Translations.Add(new SectionTranslationDto
//        //        {
//        //            LanguageCode = "ar",
//        //            Title = arTranslation?.Title ?? "",
//        //            Description = arTranslation?.Description ?? ""
//        //        });

//        //        ViewBag.PageName = pageName;
//        //        ViewBag.PageTitle = GetPageTitle(pageName);

//        //        _logger.LogDebug("Update page loaded successfully for: {PageName}", pageName);
//        //        return View("Edit", updateDto);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error loading update page for: {PageName}", pageName);
//        //        TempData["Error"] = "ErrorLoadingUpdatePage";
//        //        return RedirectToAction("Index", "Home");
//        //    }
//        //}

//        //[HttpPost]
//        //[ValidateAntiForgeryToken]
//        //public async Task<IActionResult> Edit(UpdateSectionDto updateDto, string pageName)
//        //{
//        //    try
//        //    {
//        //        _logger.LogInformation("Updating page: {PageName}", pageName);

//        //        if (!ModelState.IsValid)
//        //        {
//        //            _logger.LogWarning("Model validation failed for page: {PageName}", pageName);
//        //            ViewBag.PageName = pageName;
//        //            ViewBag.PageTitle = GetPageTitle(pageName);
//        //            TempData["Error"] = "InvalidInputData";
//        //            return View("Edit", updateDto);
//        //        }

//        //        SectionType sectionType = GetSectionTypeFromPageName(pageName);

//        //        // ✅ استخدام الدالة الخاصة بالتحديث (جميع اللغات)
//        //        var existingSection = await _sectionService.GetSectionByTypeForUpdateAsync(sectionType);

//        //        RequestResponse<Section> result;

//        //        if (existingSection != null && existingSection.Id > 0)
//        //        {
//        //            // تحديث القسم الموجود
//        //            result = await _sectionService.UpdateSectionAsync(existingSection.Id, updateDto);
//        //        }
//        //        else
//        //        {
//        //            // إنشاء قسم جديد
//        //            var createDto = new CreateSectionDto
//        //            {
//        //                Category = sectionType,
//        //                ImageUrl = updateDto.ImageUrl,
//        //                Translations = updateDto.Translations
//        //            };
//        //            var createResult = await _sectionService.CreateSectionAsync(createDto);
//        //            result = createResult;
//        //        }

//        //        if (result.IsSuccess)
//        //        {
//        //            _logger.LogInformation("Successfully updated page: {PageName}", pageName);
//        //            TempData["Success"] = "PageUpdatedSuccessfully";
//        //        }
//        //        else
//        //        {
//        //            _logger.LogWarning("Failed to update page {PageName}: {Message}", pageName, result.Message);
//        //            TempData["Error"] = result.Message;
//        //        }

//        //        return RedirectToAction("Update", new { pageName = pageName });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Unexpected error updating page: {PageName}", pageName);
//        //        TempData["Error"] = "UnexpectedErrorUpdatingPage";
//        //        ViewBag.PageName = pageName;
//        //        ViewBag.PageTitle = GetPageTitle(pageName);
//        //        return View("Update", updateDto);
//        //    }
//        //}

//        //// GET: About/Index (للإدارة)
//        //[HttpGet]
//        //public async Task<IActionResult> Index()
//        //{
//        //    try
//        //    {
//        //        _logger.LogInformation("Loading About sections index page");

//        //        // جلب جميع أقسام About باستخدام الدوال الخاصة بالإدارة
//        //        var aboutSections = await _sectionService.GetSectionByTypeAdminAsync(SectionType.AboutUs);
//        //        var strategySections = await _sectionService.GetSectionByTypeAdminAsync(SectionType.Strategy_Goals);
//        //        var directorSections = await _sectionService.GetSectionByTypeAdminAsync(SectionType.DirectorWord);

//        //        var allSections = new List<SectionDto>();
//        //        if (aboutSections!=null) allSections.Add(aboutSections);
//        //        if (strategySections != null) allSections.Add(strategySections);
//        //        if (directorSections != null) allSections.Add(directorSections);

//        //        _logger.LogDebug("Loaded {Count} About sections", allSections.Count);
//        //        return View("Index", allSections);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, "Error loading About sections index page");
//        //        TempData["Error"] = _localizer["ErrorLoadingAboutSections"];
//        //        return View("Index", new List<SectionDto>());
//        //    }
//        //}

//        [HttpGet]
//        [Authorize(Policy = Policies.WebsiteInformation.View)]

//        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 12)
//        {
//            try
//            {
//                _logger.LogInformation("Loading About sections index page");

//                // جلب جميع أقسام About باستخدام الدوال الخاصة بالإدارة
//                var aboutSections = await _sectionService.GetSectionByTypeAdminAsync(SectionType.AboutUs);
//                var strategySections = await _sectionService.GetSectionByTypeAdminAsync(SectionType.Strategy_Goals);
//                var directorSections = await _sectionService.GetSectionByTypeAdminAsync(SectionType.DirectorWord);

//                var allSections = new List<SectionDto>();
//                if (aboutSections != null) allSections.Add(aboutSections);
//                if (strategySections != null) allSections.Add(strategySections);
//                if (directorSections != null) allSections.Add(directorSections);

//                // تطبيق التقسيم إلى صفحات
//                var totalCount = allSections.Count;
//                var pagedItems = allSections
//                    .Skip((pageNumber - 1) * pageSize)
//                    .Take(pageSize)
//                    .ToList();

//                var pagedResult = new PagedResult<SectionDto>
//                {
//                    Items = pagedItems,
//                    TotalCount = totalCount,
//                    PageNumber = pageNumber,
//                    PageSize = pageSize
//                };

//                _logger.LogDebug("Loaded {Count} About sections out of {Total}", pagedItems.Count, totalCount);
//                return View("Index", pagedResult);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error loading About sections index page");
//                TempData["Error"] = _localizer["ErrorLoadingAboutSections"];
//                return View("Index", new PagedResult<SectionDto>());
//            }
//        }
//        // === دوال مساعدة ===
//        private SectionDto CreateDefaultSection(SectionType sectionType)
//        {
//            var sectionName = sectionType switch
//            {
//                SectionType.AboutUs => "AboutUs",
//                SectionType.Strategy_Goals => "StrategyGoals",
//                SectionType.DirectorWord => "DirectorWord",
//                _ => "AboutPage"
//            };

//            return new SectionDto
//            {
//                Translations = new List<SectionTranslationDto>
//                {
//                    new SectionTranslationDto
//                    {
//                        Title = sectionName,
//                        Description = "ContentNotAvailable",
//                        LanguageCode = "en"
//                    },
//                    new SectionTranslationDto
//                    {
//                        Title = sectionName,
//                        Description = "ContentNotAvailable",
//                        LanguageCode = "ar"
//                    }
//                }
//            };
//        }
//        [HttpGet]
//        [Authorize(Policy = Policies.WebsiteInformation.Edit)]

//        public async Task<IActionResult> Edit(int id)  // تغيير المعامل إلى id
//        {
//            try
//            {
//                _logger.LogInformation("Loading update page for section ID: {Id}", id);

//                // ✅ جلب القسم باستخدام الـ ID
//                var section2 = await _sectionService.GetSectionByIdAsync(id);
//                var section = await _sectionService.GetSectionByTypeAdminAsync(section2.Category);


//                if (section == null)
//                {
//                    _logger.LogWarning("Section with ID {Id} not found", id);
//                    TempData["Error"] = "SectionNotFound";
//                    return RedirectToAction("Index");
//                }

//                var updateDto = new UpdateSectionDto
//                {
//                    Category = section.Category,
//                    ImageUrl = section?.ImageUrl,
//                    Translations = new List<SectionTranslationDto>()
//                };

//                // ✅ البحث عن الترجمات الموجودة أو إنشاء جديدة
//                var enTranslation = section?.Translations?.FirstOrDefault(t => t.LanguageCode == "en");
//                var arTranslation = section?.Translations?.FirstOrDefault(t => t.LanguageCode == "ar");

//                // ✅ إضافة الترجمة الإنجليزية (دائماً في الفهرس 0)
//                updateDto.Translations.Add(new SectionTranslationDto
//                {
//                    LanguageCode = "en",
//                    Title = enTranslation?.Title ?? "",
//                    Description = enTranslation?.Description ?? ""
//                });

//                // ✅ إضافة الترجمة العربية (دائماً في الفهرس 1)
//                updateDto.Translations.Add(new SectionTranslationDto
//                {
//                    LanguageCode = "ar",
//                    Title = arTranslation?.Title ?? "",
//                    Description = arTranslation?.Description ?? ""
//                });

//                ViewBag.PageName = GetPageNameFromSectionType(section.Category);
//                ViewBag.PageTitle = GetPageTitle(GetPageNameFromSectionType(section.Category));
//                ViewBag.SectionId = id; // إرسال الـ ID للاستخدام في النموذج

//                _logger.LogDebug("Update page loaded successfully for section ID: {Id}", id);
//                return View("Edit", updateDto);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error loading update page for section ID: {Id}", id);
//                TempData["Error"] = "ErrorLoadingUpdatePage";
//                return RedirectToAction("Index");
//            }
//        }

//        [HttpPost]
//        [Authorize(Policy = Policies.WebsiteInformation.Edit)]

//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, UpdateSectionDto updateDto)  // إضافة id كمعامل
//        {
//            try
//            {
//                _logger.LogInformation("Updating section ID: {Id}", id);

//                if (!ModelState.IsValid)
//                {
//                    _logger.LogWarning("Model validation failed for section ID: {Id}", id);

//                    // إعادة تعيين PageName و PageTitle للعرض
//                    var section = await _sectionService.GetSectionByIdAsync(id);
//                    ViewBag.PageName = GetPageNameFromSectionType(section.Category);
//                    ViewBag.PageTitle = GetPageTitle(GetPageNameFromSectionType(section.Category));
//                    ViewBag.SectionId = id;

//                    TempData["Error"] = "InvalidInputData";
//                    return View("Edit", updateDto);
//                }

//                // ✅ استخدام الـ ID مباشرة للتحديث
//                var result = await _sectionService.UpdateSectionAsync(id, updateDto);

//                if (result.IsSuccess)
//                {
//                    _logger.LogInformation("Successfully updated section ID: {Id}", id);
//                    TempData["Success"] = "PageUpdatedSuccessfully";
//                }
//                else
//                {
//                    _logger.LogWarning("Failed to update section ID {Id}: {Message}", id, result.Message);
//                    TempData["Error"] = result.Message;
//                }

//                return RedirectToAction("Index"); // العودة للقائمة الرئيسية
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Unexpected error updating section ID: {Id}", id);
//                TempData["Error"] = "UnexpectedErrorUpdatingPage";

//                // إعادة تعيين البيانات للعرض
//                var section = await _sectionService.GetSectionByIdAsync(id);
//                ViewBag.PageName = GetPageNameFromSectionType(section.Category);
//                ViewBag.PageTitle = GetPageTitle(GetPageNameFromSectionType(section.Category));
//                ViewBag.SectionId = id;

//                return View("Update", updateDto);
//            }
//        }

//        // دالة مساعدة جديدة
//        private string GetPageNameFromSectionType(SectionType sectionType)
//        {
//            return sectionType switch
//            {
//                SectionType.AboutUs => "about",
//                SectionType.Strategy_Goals => "strategy",
//                SectionType.DirectorWord => "director",
//                _ => "about"
//            };
//        }

//        private SectionType GetSectionTypeFromPageName(string pageName)
//        {
//            return pageName.ToLower() switch
//            {
//                "about" => SectionType.AboutUs,
//                "strategy" => SectionType.Strategy_Goals,
//                "director" => SectionType.DirectorWord,
//                _ => SectionType.AboutUs
//            };
//        }

//        private string GetPageTitle(string pageName)
//        {
//            return pageName.ToLower() switch
//            {
//                "about" =>"AboutUs",
//                "strategy" => "StrategyGoals",
//                "director" => "DirectorWord",
//                _ => "AboutPage"
//            };
//        }
//    }
//}
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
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
    public class AboutController : Controller
    {
        private readonly ISectionService _sectionService;
        private readonly IAppLocalizer _localizer;
        private readonly ILogger<AboutController> _logger;

        public AboutController(
            ISectionService sectionService,
            IAppLocalizer localizer,
            ILogger<AboutController> logger)
        {
            _sectionService = sectionService;
            _localizer = localizer;
            _logger = logger;
        }

        // === دوال العرض للزوار (بلغة واحدة) ===
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> AboutUs()
        {
            try
            {
                _logger.LogInformation("Loading About Us page");

                // ✅ استخدام الدالة المترجمة للزوار
                var section = await _sectionService.GetSectionByTypeAsync(SectionType.AboutUs);

                if (section == null)
                {
                    _logger.LogWarning("About Us section not found");
                    ViewBag.Message = _localizer["AboutUsNotFound"];
                    return View("AboutPage", CreateDefaultSection(SectionType.AboutUs));
                }

                _logger.LogDebug("About Us section loaded successfully: {SectionId}", section.Id);
                return View("AboutPage", section);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading About Us page");
                ViewBag.Message = _localizer["ErrorLoadingPage"];
                return View("AboutPage", CreateDefaultSection(SectionType.AboutUs));
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Strategy()
        {
            try
            {
                _logger.LogInformation("Loading Strategy & Goals page");

                // ✅ استخدام الدالة المترجمة للزوار
                var section = await _sectionService.GetSectionByTypeAsync(SectionType.Strategy_Goals);

                if (section == null)
                {
                    _logger.LogWarning("Strategy & Goals section not found");
                    ViewBag.Message = _localizer["StrategyGoalsNotFound"];
                    return View("AboutPage", CreateDefaultSection(SectionType.Strategy_Goals));
                }

                _logger.LogDebug("Strategy & Goals section loaded successfully: {SectionId}", section.Id);
                return View("AboutPage", section);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Strategy & Goals page");
                ViewBag.Message = _localizer["ErrorLoadingPage"];
                return View("AboutPage", CreateDefaultSection(SectionType.Strategy_Goals));
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DirectorWord()
        {
            try
            {
                _logger.LogInformation("Loading Director Word page");

                // ✅ استخدام الدالة المترجمة للزوار
                var section = await _sectionService.GetSectionByTypeAsync(SectionType.DirectorWord);

                if (section == null)
                {
                    _logger.LogWarning("Director Word section not found");
                    ViewBag.Message = _localizer["DirectorWordNotFound"];
                    return View("AboutPage", CreateDefaultSection(SectionType.DirectorWord));
                }

                _logger.LogDebug("Director Word section loaded successfully: {SectionId}", section.Id);
                return View("AboutPage", section);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Director Word page");
                ViewBag.Message = _localizer["ErrorLoadingPage"];
                return View("AboutPage", CreateDefaultSection(SectionType.DirectorWord));
            }
        }

        [HttpGet]
        [Authorize(Policy = Policies.WebsiteInformation.View)]
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 12)
        {
            try
            {
                _logger.LogInformation("Loading About sections index page");

                // جلب جميع أقسام About باستخدام الدوال الخاصة بالإدارة
                var aboutSections = await _sectionService.GetSectionByTypeAdminAsync(SectionType.AboutUs);
                var strategySections = await _sectionService.GetSectionByTypeAdminAsync(SectionType.Strategy_Goals);
                var directorSections = await _sectionService.GetSectionByTypeAdminAsync(SectionType.DirectorWord);

                var allSections = new List<SectionDto>();
                if (aboutSections != null) allSections.Add(aboutSections);
                if (strategySections != null) allSections.Add(strategySections);
                if (directorSections != null) allSections.Add(directorSections);

                // تطبيق التقسيم إلى صفحات
                var totalCount = allSections.Count;
                var pagedItems = allSections
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var pagedResult = new PagedResult<SectionDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                _logger.LogDebug("Loaded {Count} About sections out of {Total}", pagedItems.Count, totalCount);
                return View("Index", pagedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading About sections index page");
                TempData["Error"] = _localizer["ErrorLoadingAboutSections"];
                return View("Index", new PagedResult<SectionDto>());
            }
        }

        // === دوال مساعدة ===
        private SectionDto CreateDefaultSection(SectionType sectionType)
        {
            var sectionName = sectionType switch
            {
                SectionType.AboutUs => _localizer["AboutUs"],
                SectionType.Strategy_Goals => _localizer["StrategyGoals"],
                SectionType.DirectorWord => _localizer["DirectorWord"],
                _ => _localizer["AboutPage"]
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

        [HttpGet]
        [Authorize(Policy = Policies.WebsiteInformation.Edit)]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                _logger.LogInformation("Loading update page for section ID: {Id}", id);

                // ✅ جلب القسم باستخدام الـ ID
                var section2 = await _sectionService.GetSectionByIdAsync(id);
                var section = await _sectionService.GetSectionByTypeAdminAsync(section2.Category);

                if (section == null)
                {
                    _logger.LogWarning("Section with ID {Id} not found", id);
                    TempData["Error"] = _localizer["SectionNotFound"];
                    return RedirectToAction("Index");
                }

                var updateDto = new UpdateSectionDto
                {
                    Category = section.Category,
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

                ViewBag.PageName = GetPageNameFromSectionType(section.Category);
                ViewBag.PageTitle = GetPageTitle(GetPageNameFromSectionType(section.Category));
                ViewBag.SectionId = id; // إرسال الـ ID للاستخدام في النموذج

                _logger.LogDebug("Update page loaded successfully for section ID: {Id}", id);
                return View("Edit", updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading update page for section ID: {Id}", id);
                TempData["Error"] = _localizer["ErrorLoadingUpdatePage"];
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [Authorize(Policy = Policies.WebsiteInformation.Edit)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSectionDto updateDto)
        {
            try
            {
                _logger.LogInformation("Updating section ID: {Id}", id);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Model validation failed for section ID: {Id}", id);

                    // إعادة تعيين PageName و PageTitle للعرض
                    var section = await _sectionService.GetSectionByIdAsync(id);
                    ViewBag.PageName = GetPageNameFromSectionType(section.Category);
                    ViewBag.PageTitle = GetPageTitle(GetPageNameFromSectionType(section.Category));
                    ViewBag.SectionId = id;

                    TempData["Error"] = _localizer["InvalidInputData"];
                    return View("Edit", updateDto);
                }

                // ✅ استخدام الـ ID مباشرة للتحديث
                var result = await _sectionService.UpdateSectionAsync(id, updateDto);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Successfully updated section ID: {Id}", id);
                    TempData["Success"] = _localizer["PageUpdatedSuccessfully"];
                }
                else
                {
                    _logger.LogWarning("Failed to update section ID {Id}: {Message}", id, result.Message);
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction("Index"); // العودة للقائمة الرئيسية
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating section ID: {Id}", id);
                TempData["Error"] = _localizer["UnexpectedErrorUpdatingPage"];

                // إعادة تعيين البيانات للعرض
                var section = await _sectionService.GetSectionByIdAsync(id);
                ViewBag.PageName = GetPageNameFromSectionType(section.Category);
                ViewBag.PageTitle = GetPageTitle(GetPageNameFromSectionType(section.Category));
                ViewBag.SectionId = id;

                return View("Edit", updateDto);
            }
        }

        // دوال مساعدة
        private string GetPageNameFromSectionType(SectionType sectionType)
        {
            return sectionType switch
            {
                SectionType.AboutUs => "about",
                SectionType.Strategy_Goals => "strategy",
                SectionType.DirectorWord => "director",
                _ => "about"
            };
        }

        private SectionType GetSectionTypeFromPageName(string pageName)
        {
            return pageName.ToLower() switch
            {
                "about" => SectionType.AboutUs,
                "strategy" => SectionType.Strategy_Goals,
                "director" => SectionType.DirectorWord,
                _ => SectionType.AboutUs
            };
        }

        private string GetPageTitle(string pageName)
        {
            return pageName.ToLower() switch
            {
                "about" => _localizer["AboutUs"],
                "strategy" => _localizer["StrategyGoals"],
                "director" => _localizer["DirectorWord"],
                _ => _localizer["AboutPage"]
            };
        }
    }
}