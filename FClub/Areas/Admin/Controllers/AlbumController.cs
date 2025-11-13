//using FClub.Application.Contracts.Interfaces;
//using FClub.Application.Services.MediaCenter;
//using FClub.Domain.DTOS.Album;
//using FClub.Domain.DTOS.MediaFile;
//using FClub.Domain.DTOS.MediaItem;
//using FClub.Domain.Enums;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.Extensions.Localization;

//namespace FClub.Areas.Admin.Controllers
//{
//    [Area("Admin")]

//    public class AlbumController : Controller
//    {
//        private readonly IMediaService _albumService;
//        private readonly IStringLocalizer<AlbumController> _localizer;
//        private readonly ILogger<AlbumController> _logger;
//        public AlbumController(IMediaService albumService,
//        IStringLocalizer<AlbumController> localizer,
//        ILogger<AlbumController> logger
//      )
//        {
//            _albumService = albumService;
//            _localizer = localizer;
//            _logger = logger;

//        }
//        // GET: /Album/Images
//        public async Task<IActionResult> Images()
//        {
//            try
//            {
//                var albums = await _albumService.GetAllAlbumsByTypeAsync(MediaType.Image);

//                ViewBag.PageTitle = "ألبومات الصور";
//                ViewBag.MediaType = "Image";

//                return View("Index", albums);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error loading image albums page");
//                TempData["Error"] = "حدث خطأ أثناء تحميل ألبومات الصور";
//                return RedirectToAction("Index", "Home");
//            }
//        }
//        // GET: /Album/Videos
//        public async Task<IActionResult> Videos()
//        {
//            try
//            {
//                var albums = await _albumService.GetAllAlbumsByTypeAsync(MediaType.Video);

//                ViewBag.PageTitle = "ألبومات الفيديو";
//                ViewBag.MediaType = "Video";

//                return View("Index", albums);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error loading video albums page");
//                TempData["Error"] = "حدث خطأ أثناء تحميل ألبومات الفيديو";
//                return RedirectToAction("Index", "Home");
//            }
//        }


//        //    // GET: Admin/Album
//        //    public async Task<IActionResult> Index(EntityType? entityType = null, bool activeOnly = true)
//        //    {
//        //        try
//        //        {
//        //            List<AlbumDto> albums;

//        //            if (entityType.HasValue)
//        //            {
//        //                albums = await _albumService.GetAlbumsByEntityAsync(entityType.Value);
//        //            }
//        //            else if (activeOnly)
//        //            {
//        //                albums = await _albumService.GetActiveAlbumsAsync();
//        //            }
//        //            else
//        //            {
//        //                albums = await _albumService.GetLocalizedAlbumsAsync();
//        //            }

//        //            ViewBag.EntityTypes = GetEntityTypeSelectList();
//        //            ViewBag.SelectedEntityType = entityType;

//        //            return View(albums);
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error retrieving albums for index page");
//        //            TempData["Error"] = "حدث خطأ أثناء جلب البيانات";
//        //            return View(new List<AlbumDto>());
//        //        }
//        //    }

//        //    // GET: Admin/Album/Create
//        //    public IActionResult Create()
//        //    {
//        //        try
//        //        {
//        //            var model = new CreateAlbumDto
//        //            {
//        //                AlbumDate = DateTime.Now,
//        //                DisplayOrder = 0,
//        //                Translations = new List<AlbumTranslationDto>
//        //                {
//        //                    new AlbumTranslationDto { LanguageCode = "ar" },
//        //                    new AlbumTranslationDto { LanguageCode = "en" }
//        //                },
//        //                MediaItems = new List<CreateMediaItemDto>()
//        //            };

//        //            ViewBag.EntityTypes = GetEntityTypeSelectList();
//        //            return View(model);
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error loading create album page");
//        //            TempData["Error"] = "حدث خطأ أثناء تحميل الصفحة";
//        //            return RedirectToAction(nameof(Index));
//        //        }
//        //    }

//        //    // POST: Admin/Album/Create
//        //    [HttpPost]
//        //    [ValidateAntiForgeryToken]
//        //    public async Task<IActionResult> Create(CreateAlbumDto createDto)
//        //    {
//        //        try
//        //        {
//        //            if (!ModelState.IsValid)
//        //            {
//        //                ViewBag.EntityTypes = GetEntityTypeSelectList();
//        //                return View(createDto);
//        //            }

//        //            var result = await _albumService.CreateAlbumAsync(createDto);

//        //            if (result.IsSuccess)
//        //            {
//        //                TempData["Success"] = "تم إنشاء الألبوم بنجاح";
//        //                return RedirectToAction(nameof(Index));
//        //            }

//        //            TempData["Error"] = result.Message;
//        //            ViewBag.EntityTypes = GetEntityTypeSelectList();
//        //            return View(createDto);
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error creating album");
//        //            TempData["Error"] = "حدث خطأ أثناء إنشاء الألبوم";
//        //            ViewBag.EntityTypes = GetEntityTypeSelectList();
//        //            return View(createDto);
//        //        }
//        //    }

//        //    // GET: Admin/Album/Edit/5
//        //    public async Task<IActionResult> Edit(int id)
//        //    {
//        //        try
//        //        {
//        //            var album = await _albumService.GetAlbumByIdAsync(id);
//        //            if (album == null)
//        //            {
//        //                TempData["Error"] = "الألبوم غير موجود";
//        //                return RedirectToAction(nameof(Index));
//        //            }

//        //            var updateDto = new UpdateAlbumDto
//        //            {
//        //                CoverImageUrl = album.CoverImageUrl,
//        //                AlbumDate = album.AlbumDate,
//        //                EntityType = album.EntityType,
//        //                EntityId = album.EntityId,
//        //                IsActive = album.IsActive,
//        //                DisplayOrder = album.DisplayOrder,
//        //                Translations = album.Translations?.ToList() ?? new List<AlbumTranslationDto>(),
//        //                MediaItems = album.MediaItems?.Select(m => new UpdateMediaItemDto
//        //                {
//        //                    Id = m.Id,
//        //                    Type = m.Type,
//        //                    Url = m.Url,
//        //                    ThumbnailUrl = m.ThumbnailUrl,
//        //                    Caption = m.Caption,
//        //                    DisplayOrder = m.DisplayOrder
//        //                }).ToList() ?? new List<UpdateMediaItemDto>()
//        //            };

//        //            ViewBag.EntityTypes = GetEntityTypeSelectList();
//        //            ViewBag.AlbumId = id;
//        //            return View(updateDto);
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error loading edit album page for ID: {AlbumId}", id);
//        //            TempData["Error"] = "حدث خطأ أثناء تحميل الصفحة";
//        //            return RedirectToAction(nameof(Index));
//        //        }
//        //    }

//        //    // POST: Admin/Album/Edit/5
//        //    [HttpPost]
//        //    [ValidateAntiForgeryToken]
//        //    public async Task<IActionResult> Edit(int id, UpdateAlbumDto updateDto)
//        //    {
//        //        try
//        //        {
//        //            if (id <= 0)
//        //            {
//        //                TempData["Error"] = "معرف الألبوم غير صالح";
//        //                return RedirectToAction(nameof(Index));
//        //            }

//        //            if (!ModelState.IsValid)
//        //            {
//        //                ViewBag.EntityTypes = GetEntityTypeSelectList();
//        //                ViewBag.AlbumId = id;
//        //                return View(updateDto);
//        //            }

//        //            var result = await _albumService.UpdateAlbumAsync(id, updateDto);

//        //            if (result.IsSuccess)
//        //            {
//        //                TempData["Success"] = "تم تحديث الألبوم بنجاح";
//        //                return RedirectToAction(nameof(Index));
//        //            }

//        //            TempData["Error"] = result.Message;
//        //            ViewBag.EntityTypes = GetEntityTypeSelectList();
//        //            ViewBag.AlbumId = id;
//        //            return View(updateDto);
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error updating album with ID: {AlbumId}", id);
//        //            TempData["Error"] = "حدث خطأ أثناء تحديث الألبوم";
//        //            ViewBag.EntityTypes = GetEntityTypeSelectList();
//        //            ViewBag.AlbumId = id;
//        //            return View(updateDto);
//        //        }
//        //    }

//        //    // POST: Admin/Album/Delete/5
//        //    [HttpPost]
//        //    [ValidateAntiForgeryToken]
//        //    public async Task<IActionResult> Delete(int id)
//        //    {
//        //        try
//        //        {
//        //            if (id <= 0)
//        //            {
//        //                TempData["Error"] = "معرف الألبوم غير صالح";
//        //                return RedirectToAction(nameof(Index));
//        //            }

//        //            var result = await _albumService.DeleteAlbumAsync(id);

//        //            if (result.IsSuccess)
//        //            {
//        //                TempData["Success"] = "تم حذف الألبوم بنجاح";
//        //            }
//        //            else
//        //            {
//        //                TempData["Error"] = result.Message;
//        //            }

//        //            return RedirectToAction(nameof(Index));
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error deleting album with ID: {AlbumId}", id);
//        //            TempData["Error"] = "حدث خطأ أثناء حذف الألبوم";
//        //            return RedirectToAction(nameof(Index));
//        //        }
//        //    }

//        //    // POST: Admin/Album/ToggleStatus/5
//        //    [HttpPost]
//        //    [ValidateAntiForgeryToken]
//        //    public async Task<IActionResult> ToggleStatus(int id)
//        //    {
//        //        try
//        //        {
//        //            if (id <= 0)
//        //            {
//        //                TempData["Error"] = "معرف الألبوم غير صالح";
//        //                return RedirectToAction(nameof(Index));
//        //            }

//        //            var album = await _albumService.GetAlbumByIdAsync(id);
//        //            if (album == null)
//        //            {
//        //                TempData["Error"] = "الألبوم غير موجود";
//        //                return RedirectToAction(nameof(Index));
//        //            }

//        //            var updateDto = new UpdateAlbumDto
//        //            {
//        //                CoverImageUrl = album.CoverImageUrl,
//        //                AlbumDate = album.AlbumDate,
//        //                EntityType = album.EntityType,
//        //                EntityId = album.EntityId,
//        //                IsActive = !album.IsActive,
//        //                DisplayOrder = album.DisplayOrder,
//        //                Translations = album.Translations?.ToList() ?? new List<AlbumTranslationDto>()
//        //            };

//        //            var result = await _albumService.UpdateAlbumAsync(id, updateDto);

//        //            if (result.IsSuccess)
//        //            {
//        //                var status = updateDto.IsActive ? "مفعل" : "غير مفعل";
//        //                TempData["Success"] = $"تم {status} الألبوم بنجاح";
//        //            }
//        //            else
//        //            {
//        //                TempData["Error"] = result.Message;
//        //            }

//        //            return RedirectToAction(nameof(Index));
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error toggling album status for ID: {AlbumId}", id);
//        //            TempData["Error"] = "حدث خطأ أثناء تغيير حالة الألبوم";
//        //            return RedirectToAction(nameof(Index));
//        //        }
//        //    }

//        //    // POST: Admin/Album/BulkAction
//        //    [HttpPost]
//        //    [ValidateAntiForgeryToken]
//        //    public async Task<IActionResult> BulkAction(string act_all, string notact_all, int[] selectedIds)
//        //    {
//        //        try
//        //        {
//        //            if (selectedIds == null || selectedIds.Length == 0)
//        //            {
//        //                TempData["Error"] = "لم يتم تحديد أي ألبومات";
//        //                return RedirectToAction(nameof(Index));
//        //            }

//        //            bool success = true;
//        //            string action = "";

//        //            if (!string.IsNullOrEmpty(act_all))
//        //            {
//        //                action = "تفعيل";
//        //                foreach (var id in selectedIds)
//        //                {
//        //                    var album = await _albumService.GetAlbumByIdAsync(id);
//        //                    if (album != null)
//        //                    {
//        //                        var updateDto = new UpdateAlbumDto
//        //                        {
//        //                            CoverImageUrl = album.CoverImageUrl,
//        //                            AlbumDate = album.AlbumDate,
//        //                            EntityType = album.EntityType,
//        //                            EntityId = album.EntityId,
//        //                            IsActive = true,
//        //                            DisplayOrder = album.DisplayOrder,
//        //                            Translations = album.Translations?.ToList() ?? new List<AlbumTranslationDto>()
//        //                        };

//        //                        var result = await _albumService.UpdateAlbumAsync(id, updateDto);
//        //                        if (!result.IsSuccess)
//        //                            success = false;
//        //                    }
//        //                }
//        //            }
//        //            else if (!string.IsNullOrEmpty(notact_all))
//        //            {
//        //                action = "إلغاء تفعيل";
//        //                foreach (var id in selectedIds)
//        //                {
//        //                    var album = await _albumService.GetAlbumByIdAsync(id);
//        //                    if (album != null)
//        //                    {
//        //                        var updateDto = new UpdateAlbumDto
//        //                        {
//        //                            CoverImageUrl = album.CoverImageUrl,
//        //                            AlbumDate = album.AlbumDate,
//        //                            EntityType = album.EntityType,
//        //                            EntityId = album.EntityId,
//        //                            IsActive = false,
//        //                            DisplayOrder = album.DisplayOrder,
//        //                            Translations = album.Translations?.ToList() ?? new List<AlbumTranslationDto>()
//        //                        };

//        //                        var result = await _albumService.UpdateAlbumAsync(id, updateDto);
//        //                        if (!result.IsSuccess)
//        //                            success = false;
//        //                    }
//        //                }
//        //            }

//        //            if (success)
//        //            {
//        //                TempData["Success"] = $"تم {action} الألبومات المحددة بنجاح";
//        //            }
//        //            else
//        //            {
//        //                TempData["Warning"] = $"تم {action} بعض الألبومات مع وجود أخطاء في البعض الآخر";
//        //            }

//        //            return RedirectToAction(nameof(Index));
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            _logger.LogError(ex, "Error performing bulk action on albums");
//        //            TempData["Error"] = "حدث خطأ أثناء تنفيذ العملية";
//        //            return RedirectToAction(nameof(Index));
//        //        }
//        //    }

//        //    private List<SelectListItem> GetEntityTypeSelectList()
//        //    {
//        //        return Enum.GetValues(typeof(EntityType))
//        //            .Cast<EntityType>()
//        //            .Select(e => new SelectListItem
//        //            {
//        //                Value = e.ToString(),
//        //                Text = e.ToString()
//        //            })
//        //            .ToList();
//        //    }
//        //}
//    }
//}

////        private readonly IWebHostEnvironment _environment;

////        public AlbumController(
////            IAlbumService albumService,
////            IStringLocalizer<AlbumController> localizer,
////            ILogger<AlbumController> logger,
////            IWebHostEnvironment environment)
////        {
////            _albumService = albumService;
////            _localizer = localizer;
////            _logger = logger;
////            _environment = environment;
////        }

////        // GET: Album/EditSlider/{albumId}
////        //[HttpGet]
////        //public async Task<IActionResult> EditSlider(int albumId)
////        //{
////        //    try
////        //    {
////        //        _logger.LogInformation("Loading slider edit page for album {AlbumId}", albumId);

////        //        var album = await _albumService.GetAlbumByIdAsync(albumId);
////        //        if (album == null)
////        //        {
////        //            TempData["Error"] = _localizer["AlbumNotFound"];
////        //            return RedirectToAction("Index");
////        //        }

////        //        ViewBag.AlbumId = album.Id;
////        //        ViewBag.AlbumTitle = album.Translations?.FirstOrDefault()?.Title ?? "Slider Images";

////        //        return View("EditSlider", album.MediaItems?.OrderBy(m => m.DisplayOrder).ToList() ?? new List<MediaItemDto>());
////        //    }
////        //    catch (Exception ex)
////        //    {
////        //        _logger.LogError(ex, "Error loading slider edit page for album {AlbumId}", albumId);
////        //        TempData["Error"] = _localizer["ErrorLoadingSliderEditPage"];
////        //        return RedirectToAction("Index");
////        //    }
////        //}

////        // GET: Album/Index
////        [HttpGet]
////        //[Authorize(Roles = "Admin,Editor")]
////        public async Task<IActionResult> Index(EntityType? entityType = null)
////        {
////            try
////            {
////                _logger.LogInformation("Loading albums index page for entity type: {EntityType}", entityType);

////                List<AlbumDto> albums;

////                if (entityType.HasValue)
////                {
////                    // جلب الألبومات حسب النوع المحدد
////                    albums = await _albumService.GetAlbumsByEntityAsync(entityType.Value);
////                }
////                else
////                {
////                    // جلب جميع الألبومات (السلوك الحالي)
////                    albums = await _albumService.GetAllImageAlbumsForAdminAsync();
////                }

////                _logger.LogDebug("Loaded {Count} albums for entity type {EntityType}", albums.Count, entityType);

////                // إرسال نوع الكيان المحدد للفيو
////                ViewBag.SelectedEntityType = entityType;
////                ViewBag.EntityTypes = GetEntityTypes();

////                return View("Index", albums);
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error loading albums index page for entity type: {EntityType}", entityType);
////                TempData["Error"] = _localizer["ErrorLoadingAlbums"];

////                ViewBag.SelectedEntityType = entityType;
////                ViewBag.EntityTypes = GetEntityTypes();
////                return View("Index", new List<AlbumDto>());
////            }
////        }
////        // GET: Album/Create
////        [HttpGet]
////        public IActionResult Create(EntityType? entityType = null)
////        {
////            try
////            {
////                _logger.LogInformation("Loading create album page for entity type: {EntityType}", entityType);

////                var createDto = new CreateAlbumDto
////                {
////                    EntityType = entityType ?? EntityType.ImageAlbum, // القيمة الافتراضية أو المحددة
////                    Translations = new List<AlbumTranslationDto>
////            {
////                new AlbumTranslationDto { LanguageCode = "en", Title = "", Description = "" },
////                new AlbumTranslationDto { LanguageCode = "ar", Title = "", Description = "" }
////            },
////                    MediaItems = new List<CreateMediaItemDto>()
////                };

////                ViewBag.EntityTypes = GetEntityTypes();
////                ViewBag.SelectedEntityType = entityType;

////                return View("Create", createDto);
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error loading create album page");
////                TempData["Error"] = _localizer["ErrorLoadingCreatePage"];
////                return RedirectToAction("Index");
////            }
////        }

////        // POST: Album/Create
////        [HttpPost]
////        [ValidateAntiForgeryToken]
////        public async Task<IActionResult> Create(CreateAlbumDto createDto)
////        {
////            try
////            {
////                _logger.LogInformation("Creating new album");

////                if (!ModelState.IsValid)
////                {
////                    _logger.LogWarning("Model validation failed for new album");
////                    ViewBag.EntityTypes = GetEntityTypes();
////                    TempData["Error"] = _localizer["InvalidInputData"];
////                    return View("Create", createDto);
////                }

////                // Handle file upload for cover image
////                if (Request.Form.Files["CoverImageFile"] != null)
////                {
////                    var coverImageFile = Request.Form.Files["CoverImageFile"];
////                    if (coverImageFile.Length > 0)
////                    {
////                        var coverImageUrl = await UploadFileAsync(coverImageFile, "albums/covers");
////                        createDto.CoverImageUrl = coverImageUrl;
////                    }
////                }

////                var result = await _albumService.CreateAlbumAsync(createDto);

////                if (result.IsSuccess)
////                {
////                    _logger.LogInformation("Successfully created new album {AlbumId}", result.Data);
////                    TempData["Success"] = _localizer["AlbumCreatedSuccessfully"];
////                }
////                else
////                {
////                    _logger.LogWarning("Failed to create new album: {Message}", result.Message);
////                    TempData["Error"] = result.Message;
////                }

////                return RedirectToAction("Index");
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Unexpected error creating new album");
////                ViewBag.EntityTypes = GetEntityTypes();
////                TempData["Error"] = _localizer["UnexpectedErrorCreatingAlbum"];
////                return View("Create", createDto);
////            }
////        }

////        // GET: Album/Edit/{id}
////        [HttpGet]
////        public async Task<IActionResult> Edit(int id)
////        {
////            try
////            {
////                _logger.LogInformation("Loading edit page for album {AlbumId}", id);

////                if (id <= 0)
////                {
////                    _logger.LogWarning("Invalid album ID: {AlbumId}", id);
////                    TempData["Error"] = _localizer["InvalidAlbumId"];
////                    return RedirectToAction("Index");
////                }

////                var album = await _albumService.GetAlbumByIdAsync(id);
////                if (album == null)
////                {
////                    _logger.LogWarning("Album not found: {AlbumId}", id);
////                    TempData["Error"] = _localizer["AlbumNotFound"];
////                    return RedirectToAction("Index");
////                }

////                var updateDto = new UpdateAlbumDto
////                {
////                    EntityType = album.EntityType,
////                    EntityId = album.EntityId,
////                    CoverImageUrl = album.CoverImageUrl,
////                    AlbumDate = album.AlbumDate,
////                    DisplayOrder = album.DisplayOrder,
////                    IsActive = album.IsActive,
////                    Translations = album.Translations?.Select(t => new AlbumTranslationDto
////                    {
////                        LanguageCode = t.LanguageCode,
////                        Title = t.Title,
////                        Description = t.Description
////                    }).ToList() ?? new List<AlbumTranslationDto>(),
////                    MediaItems = album.MediaItems?.Select(m => new UpdateMediaItemDto
////                    {
////                        Id = m.Id,
////                        Type = m.Type,
////                        Url = m.Url,
////                        ThumbnailUrl = m.ThumbnailUrl,
////                        Caption = m.Caption,
////                        DisplayOrder = m.DisplayOrder
////                    }).ToList() ?? new List<UpdateMediaItemDto>()
////                };

////                // إذا لم يكن هناك ترجمات، ننشئ ترجمات افتراضية
////                if (!updateDto.Translations.Any())
////                {
////                    updateDto.Translations = new List<AlbumTranslationDto>
////                    {
////                        new AlbumTranslationDto { LanguageCode = "en", Title = "", Description = "" },
////                        new AlbumTranslationDto { LanguageCode = "ar", Title = "", Description = "" }
////                    };
////                }

////                ViewBag.AlbumId = id;
////                ViewBag.AlbumTitle = album.Translations?.FirstOrDefault()?.Title ?? "Edit Album";
////                ViewBag.EntityTypes = GetEntityTypes();

////                _logger.LogDebug("Edit page loaded successfully for album {AlbumId}", id);
////                return View("Edit", updateDto);
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error loading edit page for album {AlbumId}", id);
////                TempData["Error"] = _localizer["ErrorLoadingEditPage"];
////                return RedirectToAction("Index");
////            }
////        }

////        // POST: Album/Edit/{id}
////        [HttpPost]
////        [ValidateAntiForgeryToken]
////        public async Task<IActionResult> Edit(int id, UpdateAlbumDto updateDto)
////        {
////            try
////            {
////                _logger.LogInformation("Updating album {AlbumId}", id);

////                if (!ModelState.IsValid)
////                {
////                    _logger.LogWarning("Model validation failed for album {AlbumId}", id);
////                    ViewBag.AlbumId = id;
////                    ViewBag.AlbumTitle = updateDto.Translations?.FirstOrDefault()?.Title ?? "Edit Album";
////                    ViewBag.EntityTypes = GetEntityTypes();
////                    TempData["Error"] = _localizer["InvalidInputData"];
////                    return View("Edit", updateDto);
////                }

////                // Handle file upload for cover image
////                if (Request.Form.Files["CoverImageFile"] != null)
////                {
////                    var coverImageFile = Request.Form.Files["CoverImageFile"];
////                    if (coverImageFile.Length > 0)
////                    {
////                        var coverImageUrl = await UploadFileAsync(coverImageFile, "albums/covers");
////                        updateDto.CoverImageUrl = coverImageUrl;
////                    }
////                }

////                var result = await _albumService.UpdateAlbumAsync(id, updateDto);

////                if (result.IsSuccess)
////                {
////                    _logger.LogInformation("Successfully updated album {AlbumId}", id);
////                    TempData["Success"] = _localizer["AlbumUpdatedSuccessfully"];
////                }
////                else
////                {
////                    _logger.LogWarning("Failed to update album {AlbumId}: {Message}", id, result.Message);
////                    TempData["Error"] = result.Message;
////                }

////                return RedirectToAction("Index");
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Unexpected error updating album {AlbumId}", id);
////                ViewBag.AlbumId = id;
////                ViewBag.AlbumTitle = updateDto.Translations?.FirstOrDefault()?.Title ?? "Edit Album";
////                ViewBag.EntityTypes = GetEntityTypes();
////                TempData["Error"] = _localizer["UnexpectedErrorUpdatingAlbum"];
////                return View("Edit", updateDto);
////            }
////        }

////        // POST: Album/Delete/{id}
////        [HttpPost]
////        [ValidateAntiForgeryToken]
////        public async Task<IActionResult> Delete(int id)
////        {
////            try
////            {
////                _logger.LogInformation("Deleting album {AlbumId}", id);

////                if (id <= 0)
////                {
////                    _logger.LogWarning("Invalid album ID for deletion: {AlbumId}", id);
////                    TempData["Error"] = _localizer["InvalidAlbumId"];
////                    return RedirectToAction("Index");
////                }

////                var result = await _albumService.DeleteAlbumAsync(id);

////                if (result.IsSuccess)
////                {
////                    _logger.LogInformation("Successfully deleted album {AlbumId}", id);
////                    TempData["Success"] = _localizer["AlbumDeletedSuccessfully"];
////                }
////                else
////                {
////                    _logger.LogWarning("Failed to delete album {AlbumId}: {Message}", id, result.Message);
////                    TempData["Error"] = result.Message;
////                }

////                return RedirectToAction("Index");
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Unexpected error deleting album {AlbumId}", id);
////                TempData["Error"] = _localizer["UnexpectedErrorDeletingAlbum"];
////                return RedirectToAction("Index");
////            }
////        }

////        // POST: Album/ToggleStatus/{id}
////        [HttpPost]
////        [ValidateAntiForgeryToken]
////        public async Task<IActionResult> ToggleStatus(int id)
////        {
////            try
////            {
////                _logger.LogInformation("Toggling status for album {AlbumId}", id);

////                if (id <= 0)
////                {
////                    _logger.LogWarning("Invalid album ID for status toggle: {AlbumId}", id);
////                    TempData["Error"] = _localizer["InvalidAlbumId"];
////                    return RedirectToAction("Index");
////                }

////                var album = await _albumService.GetAlbumByIdAsync(id);
////                if (album == null)
////                {
////                    _logger.LogWarning("Album not found for status toggle: {AlbumId}", id);
////                    TempData["Error"] = _localizer["AlbumNotFound"];
////                    return RedirectToAction("Index");
////                }

////                var updateDto = new UpdateAlbumDto
////                {
////                    EntityType = album.EntityType,
////                    EntityId = album.EntityId,
////                    CoverImageUrl = album.CoverImageUrl,
////                    AlbumDate = album.AlbumDate,
////                    DisplayOrder = album.DisplayOrder,
////                    IsActive = !album.IsActive,
////                    Translations = album.Translations?.Select(t => new AlbumTranslationDto
////                    {
////                        LanguageCode = t.LanguageCode,
////                        Title = t.Title,
////                        Description = t.Description
////                    }).ToList() ?? new List<AlbumTranslationDto>(),
////                    MediaItems = album.MediaItems?.Select(m => new UpdateMediaItemDto
////                    {
////                        Id = m.Id,
////                        Type = m.Type,
////                        Url = m.Url,
////                        ThumbnailUrl = m.ThumbnailUrl,
////                        Caption = m.Caption,
////                        DisplayOrder = m.DisplayOrder
////                    }).ToList() ?? new List<UpdateMediaItemDto>()
////                };

////                var result = await _albumService.UpdateAlbumAsync(id, updateDto);

////                if (result.IsSuccess)
////                {
////                    _logger.LogInformation("Successfully toggled status for album {AlbumId}", id);
////                    TempData["Success"] = _localizer["AlbumStatusUpdatedSuccessfully"];
////                }
////                else
////                {
////                    _logger.LogWarning("Failed to toggle status for album {AlbumId}: {Message}", id, result.Message);
////                    TempData["Error"] = result.Message;
////                }

////                return RedirectToAction("Index");
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Unexpected error toggling status for album {AlbumId}", id);
////                TempData["Error"] = _localizer["UnexpectedErrorUpdatingAlbumStatus"];
////                return RedirectToAction("Index");
////            }
////        }

////        // Helper Methods
////        private List<SelectListItem> GetEntityTypes()
////        {
////            return new List<SelectListItem>
////    {
////        new SelectListItem { Value = "", Text = _localizer["AllAlbums"].Value, Selected = !ViewBag.SelectedEntityType.HasValue },
////        new SelectListItem { Value = ((int)EntityType.ImageAlbum).ToString(), Text = "ImageAlbums", Selected = ViewBag.SelectedEntityType == EntityType.ImageAlbum },
////        new SelectListItem { Value = ((int)EntityType.VideoAlbum).ToString(), Text = "VideoAlbums", Selected = ViewBag.SelectedEntityType == EntityType.VideoAlbum },
////        new SelectListItem { Value = ((int)EntityType.Section).ToString(), Text = "SectionAlbums", Selected = ViewBag.SelectedEntityType == EntityType.Section },
////        new SelectListItem { Value = ((int)EntityType.Event).ToString(), Text = "EventAlbums", Selected = ViewBag.SelectedEntityType == EntityType.Event }
////    };
////        }

////        private async Task<string> UploadFileAsync(IFormFile file, string folderPath)
////        {
////            try
////            {
////                if (file == null || file.Length == 0)
////                    return null;

////                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folderPath);
////                if (!Directory.Exists(uploadsFolder))
////                    Directory.CreateDirectory(uploadsFolder);

////                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
////                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

////                using (var fileStream = new FileStream(filePath, FileMode.Create))
////                {
////                    await file.CopyToAsync(fileStream);
////                }

////                return $"/uploads/{folderPath}/{uniqueFileName}";
////            }
////            catch (Exception ex)
////            {
////                _logger.LogError(ex, "Error uploading file");
////                return null;
////            }
////        }
////    }

////}
