using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Areas.Admin.VM;
using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.DTOS.MediaFile;
using FClub.Domain.DTOS.MediaItem;
using FClub.Domain.DTOS.Slider;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]

    public class SliderController : Controller
    {
        private readonly ISliderService _sliderService;
        private readonly IAppLocalizer _localizer;
        private readonly ILogger<SliderController> _logger;

        public SliderController(
            ISliderService sliderService,
            IAppLocalizer localizer,
            ILogger<SliderController> logger)
        {
            _sliderService = sliderService;
            _localizer = localizer;
            _logger = logger;
        }
        // GET: Admin/Slider/Album/5
        [Authorize(Policy = Policies.Media.Upload)]

        public async Task<IActionResult> Album()
        {
            try
            {
                var album = await _sliderService.GetOrCreateAlbumWithMediaAsync();
                if (album == null)
                {
                    TempData["Error"] = "السلايدر غير موجود";
                    return RedirectToAction("Index","Home");
                }

                ViewBag.AlbumId = album.Id;
                ViewBag.AlbumTitle = $"سلايدر - {album.MediaItems?.Count ?? 0} صورة";
                ViewBag.AlbumType = MediaType.Image; // السلايدر يكون للصور فقط

                return View(album.MediaItems ?? new List<MediaDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading media for slider ");
                TempData["Error"] = "حدث خطأ أثناء تحميل الصور";
                return RedirectToAction("Index","Home");
            }
        }

        // GET: Admin/Slider/EditAlbum/5
        [Authorize(Policy = Policies.Media.Upload)]

        public async Task<IActionResult> EditAlbum()
        {
            try
            {
                var album = await _sliderService.GetAlbumWithMediaAsync();
                if (album == null)
                {
                    TempData["Error"] = "السلايدر غير موجود";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.AlbumId = album.Id;
                ViewBag.AlbumTitle = $"سلايدر - {album.MediaItems?.Count ?? 0} صورة";
                ViewBag.AlbumType = MediaType.Image;

                return View(album.MediaItems ?? new List<MediaDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading edit slider page ");
                TempData["Error"] = "حدث خطأ أثناء تحميل الصفحة";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Authorize(Policy = Policies.Media.Upload)]

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAlbum(int id, UpdateMediaAlbumDto updateDto)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["Error"] = "معرف السلايدر غير صالح";
                    return RedirectToAction(nameof(Index));
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.AlbumId = id;
                    return View(updateDto);
                }

                var result = await _sliderService.UpdateAlbumAsync(id, updateDto);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم تحديث السلايدر بنجاح";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = result.Message;
                ViewBag.AlbumId = id;
                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating slider with ID: {SliderId}", id);
                TempData["Error"] = "حدث خطأ أثناء تحديث السلايدر";
                ViewBag.AlbumId = id;
                return View(updateDto);
            }
        }
        [HttpGet]
        [Authorize(Policy = Policies.Media.Upload)]

        public async Task<IActionResult> AddMediaToAlbum()
        {
            try
            {
                var currentAlbum = await _sliderService.GetAlbumWithMediaAsync();

                if (currentAlbum == null)
                {
                    TempData["ErrorMessage"] = "لم يتم العثور على السلايدر";
                    return RedirectToAction("Album");
                }

                var viewModel = new AddSliderImageViewModel
                {
                    AlbumId = currentAlbum.Id
                };

                ViewBag.MediaCount = currentAlbum.MediaItems?.Count ?? 0;

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading add media form");
                TempData["ErrorMessage"] = "حدث خطأ أثناء تحميل الصفحة";
                return RedirectToAction("Album");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Media.Upload)]

        public async Task<IActionResult> AddMediaToAlbum(AddSliderImageViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // إعادة تحميل البيانات إذا كان هناك أخطاء في النموذج
                    var currentAlbum0 = await _sliderService.GetAlbumWithMediaAsync();
                    ViewBag.MediaCount = currentAlbum0?.MediaItems?.Count ?? 0;
                    return View(model);
                }

                var currentAlbum = await _sliderService.GetAlbumWithMediaAsync();

                if (currentAlbum?.MediaItems?.Count >= 4)
                {
                    TempData["Error"] = "لا يمكن إضافة أكثر من 4 صور في السلايدر";
                    return RedirectToAction(nameof(EditAlbum));
                }

                // رفع الملف
                var uploadResult = await UploadFileAsync(model.MediaFile!);
                if (!uploadResult.IsSuccess)
                {
                    TempData["ErrorMessage"] = uploadResult.Message;
                    return View(model);
                }

                // إنشاء الـ DTO
                var createDto = new CreateMediaDto
                {
                    Url = uploadResult.Data??"",
                    TitleAr = model.TitleAr,
                    TitleEn = model.TitleEn,
                    CaptionAr = model.CaptionAr,
                    CaptionEn = model.CaptionEn,
                    Type = MediaType.Image
                };

                // إضافة الوسائط
                var result = await _sliderService.AddMediaToAlbumAsync(model.AlbumId, createDto);

                if (result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "تم إضافة الصورة للسلايدر بنجاح";
                    return RedirectToAction("Album");
                }

                TempData["ErrorMessage"] = result.Message;
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding media to slider {SliderId}", model.AlbumId);
                TempData["ErrorMessage"] = "حدث خطأ أثناء إضافة الصورة";
                return View(model);
            }
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddMediaToAlbum(int albumId, IFormFile? MediaFile, string CaptionAr, string CaptionEn, string Url = "")
        //{
        //    try
        //    {
        //        if (albumId <= 0)
        //        {
        //            TempData["ErrorMessage"] = "معرف السلايدر غير صالح";
        //            return RedirectToAction("Album" );
        //        }
        //        var currentAlbum = await _sliderService.GetAlbumWithMediaAsync();

        //        if (currentAlbum?.MediaItems?.Count >= 4)
        //        {
        //            TempData["Error"] = "لا يمكن إضافة أكثر من 4 صور في السلايدر";
        //            return RedirectToAction(nameof(EditAlbum));
        //        }

        //        string mediaUrl = string.Empty;

        //        // التحقق من رفع الصورة
        //        if (MediaFile == null || MediaFile.Length == 0)
        //        {
        //            TempData["ErrorMessage"] = "يجب رفع صورة للسلايدر";
        //            return RedirectToAction("Album");
        //        }

        //        // رفع الملف للحصول على الـ URL
        //        var uploadResult = await UploadFileAsync(MediaFile);
        //        if (!uploadResult.IsSuccess)
        //        {
        //            TempData["ErrorMessage"] = uploadResult.Message;
        //            return RedirectToAction("Album");
        //        }
        //        mediaUrl = uploadResult.Data;

        //        // إنشاء الـ DTO
        //        var createDto = new CreateMediaDto
        //        {
        //            Url = mediaUrl,
        //            CaptionAr = CaptionAr,
        //            CaptionEn=CaptionEn,
        //            Type = MediaType.Image // السلايدر للصور فقط
        //        };

        //        // إضافة الوسائط إلى السلايدر
        //        var result = await _sliderService.AddMediaToAlbumAsync(albumId, createDto);

        //        if (result.IsSuccess)
        //        {
        //            TempData["SuccessMessage"] = "تم إضافة الصورة للسلايدر بنجاح";
        //            return RedirectToAction("Album");
        //        }

        //        TempData["ErrorMessage"] = result.Message;
        //        return RedirectToAction("Album");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error adding media to slider {SliderId}", albumId);
        //        TempData["ErrorMessage"] = "حدث خطأ أثناء إضافة الصورة";
        //        return RedirectToAction("Album");
        //    }
        //}


        // POST: Admin/Slider/DeleteAlbum/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Media.Delete)]

        public async Task<IActionResult> DeleteAlbum(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["Error"] = "معرف السلايدر غير صالح";
                    return RedirectToAction(nameof(Index));
                }

                var result = await _sliderService.DeleteAlbumAsync(id);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم حذف السلايدر بنجاح";
                }
                else
                {
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting slider with ID: {SliderId}", id);
                TempData["Error"] = "حدث خطأ أثناء حذف السلايدر";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/Slider/DeleteMedia/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Media.Delete)]

        public async Task<IActionResult> DeleteMedia(int id, int mediaId)
        {
            try
            {
                if (id <= 0 || mediaId <= 0)
                {
                    TempData["Error"] = "معرف غير صالح";
                    return RedirectToAction(nameof(Album), new { id });
                }

                var result = await _sliderService.DeleteMediaAsync(mediaId);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم حذف الصورة بنجاح";
                }
                else
                {
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction(nameof(Album), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting media ID: {MediaId} from slider ID: {SliderId}", mediaId, id);
                TempData["Error"] = "حدث خطأ أثناء حذف الصورة";
                return RedirectToAction(nameof(Album), new { id });
            }
        }

        private async Task<RequestResponse<string>> UploadFileAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return RequestResponse<string>.BadRequest("الملف غير صالح");
                }

                // التحقق من حجم الملف
                if (file.Length > 10 * 1024 * 1024) // 10MB
                {
                    return RequestResponse<string>.BadRequest("حجم الملف يجب أن يكون أقل من 10 ميجابايت");
                }

                // التحقق من نوع الملف
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return RequestResponse<string>.BadRequest("نوع الملف غير مسموح. المسموح: JPG, PNG, GIF, WebP");
                }

                // إنشاء اسم فريد للملف
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "sliders");

                // إنشاء المجلد إذا لم يكن موجوداً
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, fileName);

                // حفظ الملف
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // إرجاع الـ URL
                var fileUrl = $"/uploads/sliders/{fileName}";
                return RequestResponse<string>.Ok(fileUrl, "تم رفع الملف بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file");
                return RequestResponse<string>.InternalServerError("حدث خطأ أثناء رفع الملف");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadCoverImage(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return Json(new { success = false, message = "لم يتم اختيار ملف" });
                }

                // التحقق من حجم الملف (10MB كحد أقصى)
                if (file.Length > 10 * 1024 * 1024)
                {
                    return Json(new { success = false, message = "حجم الملف يجب أن يكون أقل من 10 ميجابايت" });
                }

                // التحقق من نوع الملف
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var fileExtension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return Json(new { success = false, message = "نوع الملف غير مسموح. المسموح: JPG, PNG, GIF, WebP" });
                }

                // إنشاء اسم فريد للملف
                var fileName = $"slider_cover_{Guid.NewGuid()}{fileExtension}";

                // المسار لحفظ الملف
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "slider-covers");

                // إنشاء المجلد إذا لم يكن موجوداً
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, fileName);

                // حفظ الملف
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // الرابط الذي سيتم حفظه في قاعدة البيانات
                var imageUrl = $"/uploads/slider-covers/{fileName}";

                return Json(new { success = true, imageUrl = imageUrl, message = "تم رفع الصورة بنجاح" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading slider cover image");
                return Json(new { success = false, message = "حدث خطأ أثناء رفع الصورة" });
            }
        }


        //public async Task<IActionResult> Index()
        //{
        //    var languageCode = GetCurrentLanguage();
        //    var sliderImages = await _sliderService.GetSliderImagesAsync(languageCode);
        //    return View(sliderImages);
        //}
        //public IActionResult Create()
        //{
        //    var model = new CreateSliderImageDto
        //    {
        //        AlbumDate = DateTime.Now,
        //        DisplayOrder = 1
        //    };
        //    return View(model); // أهمل تمرير الـ model هنا
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(CreateSliderImageDto createDto, List<IFormFile> MediaFiles)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        // لعرض أخطاء الـ ModelState للت debugging
        //        foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
        //        {
        //            Console.WriteLine(error.ErrorMessage);
        //        }
        //        return View(createDto);
        //    }

        //    try
        //    {
        //        // رفع الصور ومعالجتها
        //        for (int i = 0; i < createDto.MediaItems.Count; i++)
        //        {
        //            if (i < MediaFiles.Count && MediaFiles[i] != null && MediaFiles[i].Length > 0)
        //            {
        //                var uploadResult = await UploadImageFile(MediaFiles[i]);
        //                if (uploadResult.Success)
        //                {
        //                    createDto.MediaItems[i].Url = uploadResult.ImageUrl;
        //                    createDto.MediaItems[i].ThumbnailUrl = uploadResult.ImageUrl;
        //                    createDto.MediaItems[i].FileSize = MediaFiles[i].Length;
        //                    createDto.MediaItems[i].Type = MediaType.Image; // تأكد من تعيين النوع
        //                }
        //                else
        //                {
        //                    TempData["Error"] = "فشل في رفع أحد الصور";
        //                    return View(createDto);
        //                }
        //            }
        //        }

        //        var result = await _sliderService.AddSliderImageAsync(createDto);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = result.Message;
        //            return RedirectToAction(nameof(Index));
        //        }

        //        TempData["Error"] = result.Message;
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = $"حدث خطأ: {ex.Message}";
        //    }

        //    return View(createDto);
        //}

        //// دالة مساعدة لرفع الصور
        //private async Task<(bool Success, string ImageUrl)> UploadImageFile(IFormFile file)
        //{
        //    if (file == null || file.Length == 0)
        //        return (false, null);

        //    try
        //    {
        //        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        //        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "FImages");

        //        if (!Directory.Exists(uploadsFolder))
        //            Directory.CreateDirectory(uploadsFolder);

        //        var filePath = Path.Combine(uploadsFolder, fileName);

        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await file.CopyToAsync(stream);
        //        }

        //        var imageUrl = $"/FImages/{fileName}";
        //        return (true, imageUrl);
        //    }
        //    catch (Exception ex)
        //    {
        //        // تسجيل الخطأ
        //        return (false, null);
        //    }
        //}
        //public async Task<IActionResult> Edit(int id)
        //{
        //    var languageCode = GetCurrentLanguage();
        //    var sliderImage = await _sliderService.GetSliderImageByIdAsync(id, languageCode);

        //    if (sliderImage == null)
        //    {
        //        TempData["Error"] = _localizer["SliderImageNotFound"];
        //        return RedirectToAction(nameof(Index));
        //    }

        //    var updateDto = new UpdateSliderImageDto
        //    {
        //        CoverImageUrl = sliderImage.CoverImageUrl,
        //        AlbumDate = sliderImage.AlbumDate,
        //        IsActive = sliderImage.IsActive,
        //        DisplayOrder = sliderImage.DisplayOrder,
        //        MediaItems = sliderImage.MediaItems.Select(m => new UpdateMediaItemDto
        //        {
        //            Type = m.Type,
        //            Url = m.Url,
        //            ThumbnailUrl = m.ThumbnailUrl,
        //            Caption = m.Caption,
        //            DisplayOrder = m.DisplayOrder,
        //            FileSize = m.FileSize,
        //            Dimensions = m.Dimensions,
        //            Duration = m.Duration
        //        }).ToList(),
        //        Translations = sliderImage.Translations.Select(t => new AlbumTranslationDto
        //        {
        //            LanguageCode = t.LanguageCode,
        //            Title = t.Title,
        //            Description = t.Description
        //        }).ToList()
        //    };

        //    return View(updateDto);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, UpdateSliderImageDto updateDto)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(updateDto);
        //    }

        //    var result = await _sliderService.UpdateSliderImageAsync(id, updateDto);

        //    if (result.IsSuccess)
        //    {
        //        TempData["Success"] = result.Message;
        //        return RedirectToAction(nameof(Index));
        //    }

        //    TempData["Error"] = result.Message;
        //    return View(updateDto);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var result = await _sliderService.DeleteSliderImageAsync(id);

        //    if (result.IsSuccess)
        //    {
        //        TempData["Success"] = result.Message;
        //    }
        //    else
        //    {
        //        TempData["Error"] = result.Message;
        //    }

        //    return RedirectToAction(nameof(Index));
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> ToggleStatus(int id)
        //{
        //    var result = await _sliderService.ToggleSliderImageStatusAsync(id);

        //    if (result.IsSuccess)
        //    {
        //        TempData["Success"] = result.Message;
        //    }
        //    else
        //    {
        //        TempData["Error"] = result.Message;
        //    }

        //    return RedirectToAction(nameof(Index));
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> UpdateOrder(int id, int displayOrder)
        //{
        //    var result = await _sliderService.UpdateSliderImageOrderAsync(id, displayOrder);

        //    if (result.IsSuccess)
        //    {
        //        TempData["Success"] = result.Message;
        //    }
        //    else
        //    {
        //        TempData["Error"] = result.Message;
        //    }

        //    return RedirectToAction(nameof(Index));
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Reorder(List<int> albumIdsInOrder)
        //{
        //    var result = await _sliderService.ReorderSliderImagesAsync(albumIdsInOrder);

        //    if (result.IsSuccess)
        //    {
        //        TempData["Success"] = result.Message;
        //    }
        //    else
        //    {
        //        TempData["Error"] = result.Message;
        //    }

        //    return RedirectToAction(nameof(Index));
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> BulkAction(string action, List<int> selectedIds)
        //{
        //    if (selectedIds == null || !selectedIds.Any())
        //    {
        //        TempData["Error"] = _localizer["NoItemsSelected"];
        //        return RedirectToAction(nameof(Index));
        //    }

        //    try
        //    {
        //        switch (action)
        //        {
        //            case "activate":
        //                foreach (var id in selectedIds)
        //                {
        //                    var sliderImage = await _sliderService.GetSliderImageByIdAsync(id, GetCurrentLanguage());
        //                    if (sliderImage != null && !sliderImage.IsActive)
        //                    {
        //                        await _sliderService.ToggleSliderImageStatusAsync(id);
        //                    }
        //                }
        //                TempData["Success"] = _localizer["SelectedItemsActivated"];
        //                break;

        //            case "deactivate":
        //                foreach (var id in selectedIds)
        //                {
        //                    var sliderImage = await _sliderService.GetSliderImageByIdAsync(id, GetCurrentLanguage());
        //                    if (sliderImage != null && sliderImage.IsActive)
        //                    {
        //                        await _sliderService.ToggleSliderImageStatusAsync(id);
        //                    }
        //                }
        //                TempData["Success"] = _localizer["SelectedItemsDeactivated"];
        //                break;

        //            case "delete":
        //                foreach (var id in selectedIds)
        //                {
        //                    await _sliderService.DeleteSliderImageAsync(id);
        //                }
        //                TempData["Success"] = _localizer["SelectedItemsDeleted"];
        //                break;

        //            default:
        //                TempData["Error"] = _localizer["InvalidAction"];
        //                break;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = _localizer["BulkActionFailed"];
        //    }

        //    return RedirectToAction(nameof(Index));
        //}

        //private string GetCurrentLanguage()
        //{
        //    return System.Threading.Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
        //}
    }
}
