using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.Albums;
using FClub.Areas.Admin.VM;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Drawing.Printing;

namespace FClub.Areas.Admin.Controllers
{


    [Area("Admin")]
    public class MediaController : Controller
    {
        private readonly IMediaService _mediaService;
        private readonly IMapper _mapper;
        private readonly ILogger<MediaController> _logger;

        public MediaController(
            IMediaService mediaService,
            IMapper mapper,
            ILogger<MediaController> logger)
        {
            _mediaService = mediaService;
            _mapper = mapper;
            _logger = logger;
        }
        // GET: Admin/Media/EditAlbumProperties/5
        public async Task<IActionResult> EditAlbumProperties(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["Error"] = "معرف الألبوم غير صالح";
                    return RedirectToAction(nameof(Index));
                }

                // جلب بيانات الألبوم
                var albumResult = await _mediaService.GetAlbumByIdAsync(id);
                if (!albumResult.IsSuccess)
                {
                    TempData["Error"] = albumResult.Message;
                    return RedirectToAction(nameof(Index));
                }

                var album = albumResult.Data;

                // تحويل إلى ViewModel
                var viewModel = new UpdateMediaAlbumViewModel
                {
                    TitleAr = album.TitleAr,
                    TitleEn=album.Title,
                    CoverImageUrl = album.CoverImageUrl,
                    AlbumDate = album.AlbumDate,
                };

                ViewBag.MediaTypes = GetMediaTypeSelectList();
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading edit album properties page for ID: {AlbumId}", id);
                TempData["Error"] = "حدث خطأ أثناء تحميل صفحة التعديل";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/Media/EditAlbumProperties/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAlbumProperties(int id, UpdateMediaAlbumViewModel viewModel)
        {
            try
            {
             

                if (!ModelState.IsValid)
                {
                    ViewBag.MediaTypes = GetMediaTypeSelectList();
                    return View(viewModel);
                }

                // تحويل ViewModel إلى DTO
                var updateDto = new UpdateMediaAlbumDto
                {
                    TitleAr = viewModel.TitleAr,
                    TitleEn=viewModel.TitleEn,
                    Type = viewModel.Type,
                    CoverImageUrl = viewModel.CoverImageUrl,
                    AlbumDate = viewModel.AlbumDate,
                    DisplayOrder = viewModel.DisplayOrder,
                };

                var result = await _mediaService.UpdateAlbumAsync(id, updateDto);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم تحديث خصائص الألبوم بنجاح";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = result.Message;
                ViewBag.MediaTypes = GetMediaTypeSelectList();
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating album properties for ID: {AlbumId}", id);
                TempData["Error"] = "حدث خطأ أثناء تحديث خصائص الألبوم";
                ViewBag.MediaTypes = GetMediaTypeSelectList();
                return View(viewModel);
            }
        }
        // GET: Admin/Media
        //public async Task<IActionResult> Index(MediaType? type = null)
        //{
        //    try
        //    {
        //        List<MediaAlbumDto> albums;
        //        ViewData["Section"] = type ==MediaType.Video ? "Video" : "Image";

        //        if (type.HasValue)
        //        {
        //            albums = await _mediaService.GetAllAlbumsByTypeAsync(type.Value);
        //        }
        //        else
        //        {
        //            // جلب جميع الألبومات النشطة
        //            var imageAlbums = await _mediaService.GetActiveAlbumsByTypeAsync(MediaType.Image);
        //            var videoAlbums = await _mediaService.GetActiveAlbumsByTypeAsync(MediaType.Video);
        //            albums = imageAlbums.Concat(videoAlbums).ToList();
        //        }

        //        ViewBag.MediaTypes = GetMediaTypeSelectList();
        //        ViewBag.SelectedMediaType = type;

        //        return View(albums);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving media albums for index page");
        //        TempData["Error"] = "حدث خطأ أثناء جلب البيانات";
        //        return View(new List<MediaAlbumDto>());
        //    }
        //}
        public async Task<IActionResult> Index(MediaType? type = null, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
        

                //if (type.HasValue)
                //{
                //    albums = await _mediaService.GetAllAlbumsByTypeAsync(type.Value);
                //}
                //else
                //{
                //    // جلب جميع الألبومات النشطة
                //    var imageAlbums = await _mediaService.GetActiveAlbumsByTypeAsync(MediaType.Image);
                //    var videoAlbums = await _mediaService.GetActiveAlbumsByTypeAsync(MediaType.Video);
                //    albums = imageAlbums.Concat(videoAlbums).ToList();
                //}
                var albums = await _mediaService.GetPaginatedAlbumsByTypeAsync(MediaType.Image, pageNumber, pageSize);




                ViewBag.MediaTypes = GetMediaTypeSelectList();
                ViewBag.SelectedMediaType = MediaType.Image;

                return View(albums??new PagedResultN<MediaAlbumDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving media albums for index page");
                TempData["Error"] = "حدث خطأ أثناء جلب البيانات";
                return View(new PagedResult<MediaAlbumDto>());
            }
        }
        //public async Task<IActionResult> Index(MediaType? type = null, int pageNumber = 1, int pageSize = 10)
        //{
        //    try
        //    {
        //        PagedResultN<MediaAlbumDto> pagedResult;
        //        ViewData["Section"] = type == MediaType.Video ? "Video" : "Image";

        //        if (type.HasValue)
        //        {
        //            // استخدام الـ Pagination من الـ Repository
        //            pagedResult = await _mediaService.GetPaginatedAlbumsByTypeAsync(type.Value, pageNumber, pageSize);
        //        }
        //        else
        //        {
        //            // في حالة عدم تحديد النوع، نجلب كلا النوعين مع Pagination
        //            var imageResult = await _mediaService.GetPaginatedAlbumsByTypeAsync(MediaType.Image, pageNumber, pageSize );
        //            var videoResult = await _mediaService.GetPaginatedAlbumsByTypeAsync(MediaType.Video, pageNumber, pageSize );

        //            // دمج النتائج (قد تحتاج لتعديل هذا المنطق حسب احتياجاتك)
        //            var combinedItems = imageResult.Items.Concat(videoResult.Items).ToList();

        //            pagedResult = new PagedResultN<MediaAlbumDto>
        //            {
        //                Items = combinedItems.Take(pageSize).ToList(),
        //                TotalCount = imageResult.TotalCount + videoResult.TotalCount,
        //                PageNumber = pageNumber,
        //                PageSize = pageSize
        //            };
        //        }

        //        ViewBag.MediaTypes = GetMediaTypeSelectList();
        //        ViewBag.SelectedMediaType = type;

        //        return View(pagedResult);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving media albums for index page");
        //        TempData["Error"] = "حدث خطأ أثناء جلب البيانات";
        //        return View(new PagedResultN<MediaAlbumDto>());
        //    }
        //}
        //// GET: Admin/Media/Album/5
        //public async Task<IActionResult> Album(int id)
        //{
        //    try
        //    {
        //        var album = await _mediaService.GetAlbumWithMediaAsync(id);
        //        if (album == null)
        //        {
        //            TempData["Error"] = "الألبوم غير موجود";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        ViewBag.AlbumId = id;
        //        ViewBag.AlbumTitle = $"{album.Type} Album - {album.MediaItems?.Count ?? 0} items";
        //        return View(album.MediaItems ?? new List<MediaDto>());
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading media for album ID: {AlbumId}", id);
        //        TempData["Error"] = "حدث خطأ أثناء تحميل الوسائط";
        //        return RedirectToAction(nameof(Index));
        //    }
        //}
        [Authorize(Policy = Policies.Media.Upload)]

        // GET: Admin/Media/Album/5
        public async Task<IActionResult> Album(int id, int pageNumber = 1, int pageSize = 12)
        {
            try
            {
                var album = await _mediaService.GetAlbumWithMediaAsync(id);
                if (album == null)
                {
                    TempData["Error"] = "الألبوم غير موجود";
                    return RedirectToAction(nameof(Index));
                }

                // تحويل List إلى PagedResult
                var mediaItems = album.MediaItems ?? new List<MediaDto>();
                var pagedResult = new PagedResult<MediaDto>
                {
                    Items = mediaItems.Skip((pageNumber - 1) * pageSize).Take(pageSize),
                    TotalCount = mediaItems.Count,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                ViewBag.AlbumId = id;
                ViewBag.AlbumTitle = $"{album.Type} Album - {mediaItems.Count} items";
                return View(pagedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading media for album ID: {AlbumId}", id);
                TempData["Error"] = "حدث خطأ أثناء تحميل الوسائط";
                return RedirectToAction(nameof(Index));
            }
        }
        // GET: Admin/Media/CreateAlbum
        [Authorize(Policy = Policies.Media.Upload)]

        public IActionResult CreateAlbum(MediaType? type = null)
        {
            try
            {
                ViewData["Section"] = type == MediaType.Video ? "Video" : "Image";

                var Albumtype = MediaType.Image;
                if (type==MediaType.Video|| type==null)
                {
                    Albumtype = MediaType.Video;
                }
                var model = new CreateMediaAlbumViewModel
                {
                    AlbumDate = DateTime.Now,
                    DisplayOrder = 0,
                    Type= Albumtype
                };


                ViewBag.MediaTypes = GetMediaTypeSelectList();
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create album page");
                TempData["Error"] = "حدث خطأ أثناء تحميل الصفحة";
                return RedirectToAction(nameof(Index));
            }
        }

        //// POST: Admin/Media/CreateAlbum
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> CreateAlbum(CreateMediaAlbumViewModel createDto)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            ViewBag.MediaTypes = GetMediaTypeSelectList();
        //            return View(createDto);
        //        }

        //        var result = await _mediaService.CreateAlbumAsync(createDto);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = "تم إنشاء الألبوم بنجاح";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        TempData["Error"] = result.Message;
        //        ViewBag.MediaTypes = GetMediaTypeSelectList();
        //        return View(createDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error creating album");
        //        TempData["Error"] = "حدث خطأ أثناء إنشاء الألبوم";
        //        ViewBag.MediaTypes = GetMediaTypeSelectList();
        //        return View(createDto);
        //    }
        //}
        //// POST: Admin/Media/CreateAlbum
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> CreateAlbum(CreateMediaAlbumViewModel viewModel)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            ViewBag.MediaTypes = GetMediaTypeSelectList();
        //            return View(viewModel);
        //        }

        //        // تحويل ViewModel إلى DTO
        //        var createDto = new CreateMediaAlbumDto
        //        {
        //            Type = viewModel.Type,
        //            CoverImageUrl = viewModel.CoverImageUrl,
        //            AlbumDate = viewModel.AlbumDate,
        //            DisplayOrder = viewModel.DisplayOrder,
        //        };

        //        var result = await _mediaService.CreateAlbumAsync(createDto);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = "تم إنشاء الألبوم بنجاح";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        TempData["Error"] = result.Message;
        //        ViewBag.MediaTypes = GetMediaTypeSelectList();
        //        return View(viewModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error creating album");
        //        TempData["Error"] = "حدث خطأ أثناء إنشاء الألبوم";
        //        ViewBag.MediaTypes = GetMediaTypeSelectList();
        //        return View(viewModel);
        //    }
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Media.Upload)]

        public async Task<IActionResult> CreateAlbum(CreateMediaAlbumViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.MediaTypes = GetMediaTypeSelectList();
                return View(model);
            }

            try
            {
                var createDto = _mapper.Map<CreateMediaAlbumDto>(model);
                var result = await _mediaService.CreateAlbumAsync(createDto);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم إنشاء الألبوم بنجاح";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = result.Message;
                ViewBag.MediaTypes = GetMediaTypeSelectList();
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating album");
                TempData["Error"] = "حدث خطأ أثناء إنشاء الألبوم";
                ViewBag.MediaTypes = GetMediaTypeSelectList();
                return View(model);
            }
        }


        /// GET: Admin/Media/EditAlbum/5
        [Authorize(Policy = Policies.Media.Upload)]

        public async Task<IActionResult> EditAlbum(int id, int pageNumber = 1, int pageSize = 4)
        {
            try
            {
                var result = await _mediaService.GetAlbumWithMediaPagedAsync(id, pageNumber, pageSize);

                if (result == null)
                {
                    TempData["Error"] = "الألبوم غير موجود";
                    return RedirectToAction(nameof(Index));
                }
                ViewBag.AlbumId = id;
                ViewBag.AlbumTitle = $"Album #{id}";
                return View(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading media for album ID: {AlbumId}", id);
                TempData["Error"] = "حدث خطأ أثناء تحميل الوسائط";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Media.Upload)]

        public async Task<IActionResult> EditAlbum(int id, UpdateMediaAlbumDto updateDto)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["Error"] = "معرف الألبوم غير صالح";
                    return RedirectToAction(nameof(Index));
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.MediaTypes = GetMediaTypeSelectList();
                    ViewBag.AlbumId = id;
                    return View(updateDto);
                }

                var result = await _mediaService.UpdateAlbumAsync(id, updateDto);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم تحديث الألبوم بنجاح";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = result.Message;
                ViewBag.MediaTypes = GetMediaTypeSelectList();
                ViewBag.AlbumId = id;
                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating album with ID: {AlbumId}", id);
                TempData["Error"] = "حدث خطأ أثناء تحديث الألبوم";
                ViewBag.MediaTypes = GetMediaTypeSelectList();
                ViewBag.AlbumId = id;
                return View(updateDto);
            }
        }
        // GET: Admin/Media/EditAlbum/5
        //public async Task<IActionResult> EditAlbum(int id)
        //{
        //    try
        //    {
        //        if (id <= 0)
        //        {
        //            TempData["Error"] = "معرف الألبوم غير صالح";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        // جلب بيانات الألبوم
        //        var albumResult = await _mediaService.GetAlbumByIdAsync(id);
        //        if (!albumResult.IsSuccess)
        //        {
        //            TempData["Error"] = albumResult.Message;
        //            return RedirectToAction(nameof(Index));
        //        }

        //        var album = albumResult.Data;

        //        // جلب الوسائط
        //        var mediaResult = await _mediaService.GetMediaByAlbumIdAsync(id);

        //        // إنشاء الـ ViewModel
        //        var viewModel = new EditAlbumViewModel
        //        {
        //            Album = new UpdateMediaAlbumDto
        //            {
        //                Title = album.Title,
        //                Type = album.Type,
        //            },
        //            MediaItems = mediaResult.Data ?? new List<MediaDto>(),
        //            AlbumId = id,
        //            AlbumTitle = album.Title,
        //            AlbumType = album.Type
        //        };

        //        ViewBag.MediaTypes = GetMediaTypeSelectList();
        //        return View(viewModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading edit album page for ID: {AlbumId}", id);
        //        TempData["Error"] = "حدث خطأ أثناء تحميل صفحة التعديل";
        //        return RedirectToAction(nameof(Index));
        //    }
        //}

        // POST: Admin/Media/EditAlbum/5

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
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "media");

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
                var fileUrl = $"/uploads/media/{fileName}";
                return RequestResponse<string>.Ok(fileUrl, "تم رفع الملف بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file");
                return RequestResponse<string>.InternalServerError("حدث خطأ أثناء رفع الملف");
            }
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddMediaToAlbum(int albumId, IFormFile MediaFile, string Caption, int DisplayOrder, MediaType Type)
        //{
        //    try
        //    {
        //        if (albumId <= 0)
        //        {
        //            return Json(new { success = false, message = "معرف الألبوم غير صالح" });
        //        }

        //        string mediaUrl = string.Empty;

        //        // معالجة رفع الملف إذا كان موجوداً
        //        if (MediaFile != null && MediaFile.Length > 0)
        //        {
        //            // رفع الملف والحصول على الـ URL
        //            var uploadResult = await UploadFileAsync(MediaFile);
        //            if (!uploadResult.IsSuccess)
        //            {
        //                return Json(new { success = false, message = uploadResult.Message });
        //            }
        //            mediaUrl = uploadResult.Data;
        //        }

        //        // إنشاء الـ DTO
        //        var createDto = new CreateMediaDto
        //        {
        //            Url = mediaUrl,
        //            Caption = Caption,
        //            DisplayOrder = DisplayOrder,
        //            Type = Type
        //        };

        //        // إضافة الوسائط إلى الألبوم
        //        var result = await _mediaService.AddMediaToAlbumAsync(albumId, createDto);

        //        if (result.IsSuccess)
        //        {
        //            return Json(new { success = true, message = "تم إضافة الوسائط بنجاح" });
        //        }

        //        return Json(new { success = false, message = result.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error adding media to album {AlbumId}", albumId);
        //        return Json(new { success = false, message = "حدث خطأ أثناء إضافة الوسائط" });
        //    }
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddMediaToAlbum(int albumId, IFormFile MediaFile, string Caption, int DisplayOrder, MediaType Type, string Url = "", string ThumbnailUrl = "")
        //{
        //    try
        //    {
        //        if (albumId <= 0)
        //        {
        //            return Json(new { success = false, message = "معرف الألبوم غير صالح" });
        //        }

        //        string mediaUrl = string.Empty;

        //        // معالجة رفع الملف إذا كان موجوداً (للصور)
        //        if (MediaFile != null && MediaFile.Length > 0)
        //        {
        //            // رفع الملف والحصول على الـ URL
        //            var uploadResult = await UploadFileAsync(MediaFile);
        //            if (!uploadResult.IsSuccess)
        //            {
        //                return Json(new { success = false, message = uploadResult.Message });
        //            }
        //            mediaUrl = uploadResult.Data;
        //        }
        //        else if (!string.IsNullOrEmpty(Url))
        //        {
        //            // استخدام الرابط المباشر (للفيديو)
        //            mediaUrl = Url;
        //        }
        //        else
        //        {
        //            return Json(new { success = false, message = "يجب رفع صورة أو إدخال رابط فيديو" });
        //        }

        //        // إنشاء الـ DTO
        //        var createDto = new CreateMediaDto
        //        {
        //            Url = mediaUrl,
        //            ThumbnailUrl = ThumbnailUrl,
        //            Caption = Caption,
        //            DisplayOrder = DisplayOrder,
        //            Type = Type
        //        };

        //        // إضافة الوسائط إلى الألبوم
        //        var result = await _mediaService.AddMediaToAlbumAsync(albumId, createDto);

        //        if (result.IsSuccess)
        //        {
        //            return Json(new { success = true, message = "تم إضافة الوسائط بنجاح" });
        //        }

        //        return Json(new { success = false, message = result.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error adding media to album {AlbumId}", albumId);
        //        return Json(new { success = false, message = "حدث خطأ أثناء إضافة الوسائط" });
        //    }
        //}
        [HttpGet]
        [Authorize(Policy = Policies.Media.Upload)]

        public async Task<IActionResult> AddMedia(int id)
        {
            try
            {
                var album = await _mediaService.GetAlbumByIdAsync(id);
                if (!album.IsSuccess)
                {
                    TempData["ErrorMessage"] = "الألبوم غير موجود";
                    return RedirectToAction("Index");
                }

                ViewBag.AlbumId = id;
                ViewBag.AlbumTitle = album.Data.Title;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading add media page for album {AlbumId}", id);
                TempData["ErrorMessage"] = "حدث خطأ أثناء تحميل الصفحة";
                return RedirectToAction("Media", new { id = id });
            }
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddMediaToAlbum(int albumId, IFormFile? MediaFile, string Caption, int DisplayOrder, MediaType Type, string Url = "", string ThumbnailUrl = "")
        //{
        //    try
        //    {
        //        if (albumId <= 0)
        //        {
        //            TempData["ErrorMessage"] = "معرف الألبوم غير صالح";
        //            return RedirectToAction("Index");
        //        }

        //        string mediaUrl = string.Empty;

        //        // التحقق من النوع ووجود البيانات المناسبة
        //        if (Type == MediaType.Image)
        //        {
        //            if (MediaFile == null || MediaFile.Length == 0)
        //            {
        //                TempData["ErrorMessage"] = "يجب رفع صورة للنوع صورة";
        //                return RedirectToAction("AddMedia", new { id = albumId });
        //            }

        //            // رفع الملف للحصول على الـ URL
        //            var uploadResult = await UploadFileAsync(MediaFile);
        //            if (!uploadResult.IsSuccess)
        //            {
        //                TempData["ErrorMessage"] = uploadResult.Message;
        //                return RedirectToAction("AddMedia", new { id = albumId });
        //            }
        //            mediaUrl = uploadResult.Data;
        //        }
        //        else if (Type == MediaType.Video)
        //        {
        //            if (string.IsNullOrEmpty(Url))
        //            {
        //                TempData["ErrorMessage"] = "يجب إدخال رابط فيديو للنوع فيديو";
        //                return RedirectToAction("AddMedia", new { id = albumId });
        //            }
        //            mediaUrl = Url;

        //            // إذا لم يتم تقديم ThumbnailUrl، يمكن إنشاء واحدة افتراضية
        //            if (string.IsNullOrEmpty(ThumbnailUrl))
        //            {
        //                ThumbnailUrl = "/images/video-thumbnail-default.jpg";
        //            }
        //        }
        //        else
        //        {
        //            TempData["ErrorMessage"] = "نوع الوسائط غير مدعوم";
        //            return RedirectToAction("AddMedia", new { id = albumId });
        //        }

        //        // إنشاء الـ DTO
        //        var createDto = new CreateMediaDto
        //        {
        //            Url = mediaUrl,
        //            ThumbnailUrl = ThumbnailUrl,
        //            Caption = Caption,
        //            DisplayOrder = DisplayOrder,
        //            Type = Type
        //        };

        //        // إضافة الوسائط إلى الألبوم
        //        var result = await _mediaService.AddMediaToAlbumAsync(albumId, createDto);

        //        if (result.IsSuccess)
        //        {
        //            TempData["SuccessMessage"] = "تم إضافة الوسائط بنجاح";
        //            return RedirectToAction("Details", new { id = albumId });
        //        }

        //        TempData["ErrorMessage"] = result.Message;
        //        return RedirectToAction("AddMedia", new { id = albumId });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error adding media to album {AlbumId}", albumId);
        //        TempData["ErrorMessage"] = "حدث خطأ أثناء إضافة الوسائط";
        //        return RedirectToAction("AddMedia", new { id = albumId });
        //    }
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Media.Upload)]

        public async Task<IActionResult> AddMediaToAlbum(int albumId, IFormFile? MediaFile, string Caption, int DisplayOrder, MediaType Type, string Url = "", string ThumbnailUrl = "")
        {
            try
            {
                if (albumId <= 0)
                {
                    TempData["Error"] = "معرف الألبوم غير صالح";
                    return RedirectToAction("Album", new { id = albumId }); // تغيير هنا
                }

                string mediaUrl = string.Empty;

                // التحقق من النوع ووجود البيانات المناسبة
                if (Type == MediaType.Image)
                {
                    if (MediaFile == null || MediaFile.Length == 0)
                    {
                        TempData["Error"] = "يجب رفع صورة للنوع صورة";
                        return RedirectToAction("Album", new { id = albumId }); // تغيير هنا
                    }

                    // رفع الملف للحصول على الـ URL
                    var uploadResult = await UploadFileAsync(MediaFile);
                    if (!uploadResult.IsSuccess)
                    {
                        TempData["Error"] = uploadResult.Message;
                        return RedirectToAction("Album", new { id = albumId }); // تغيير هنا
                    }
                    mediaUrl = uploadResult.Data;
                }
                else if (Type == MediaType.Video)
                {
                    if (string.IsNullOrEmpty(Url))
                    {
                        TempData["Error"] = "يجب إدخال رابط فيديو للنوع فيديو";
                        return RedirectToAction("Album", new { id = albumId }); // تغيير هنا
                    }
                    mediaUrl = Url;

                    // إذا لم يتم تقديم ThumbnailUrl، يمكن إنشاء واحدة افتراضية
                    if (string.IsNullOrEmpty(ThumbnailUrl))
                    {
                        ThumbnailUrl = "/images/video-thumbnail-default.jpg";
                    }
                }
                else
                {
                    TempData["Error"] = "نوع الوسائط غير مدعوم";
                    return RedirectToAction("Album", new { id = albumId }); // تغيير هنا
                }

                // إنشاء الـ DTO
                var createDto = new CreateMediaDto
                {
                    Url = mediaUrl,
                    ThumbnailUrl = ThumbnailUrl,
                    Caption = Caption,
                    DisplayOrder = DisplayOrder,
                    Type = Type
                };

                // إضافة الوسائط إلى الألبوم
                var result = await _mediaService.AddMediaToAlbumAsync(albumId, createDto);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم إضافة الوسائط بنجاح";
                    return RedirectToAction("Album", new { id = albumId }); // تغيير هنا
                }

                TempData["Error"] = result.Message;
                return RedirectToAction("Album", new { id = albumId }); // تغيير هنا
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding media to album {AlbumId}", albumId);
                TempData["Error"] = "حدث خطأ أثناء إضافة الوسائط";
                return RedirectToAction("Album", new { id = albumId }); // تغيير هنا
            }
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddMediaToAlbum(int albumId, IFormFile? MediaFile, string Caption, int DisplayOrder, MediaType Type, string Url = "", string ThumbnailUrl = "")
        //{
        //    try
        //    {
        //        if (albumId <= 0)
        //        {
        //            TempData["ErrorMessage"] = "معرف الألبوم غير صالح";
        //            return RedirectToAction("Index"); // أو أي action مناسب
        //        }

        //        string mediaUrl = string.Empty;

        //        // معالجة رفع الملف إذا كان موجوداً (للصور)
        //        if (MediaFile != null && MediaFile.Length > 0)
        //        {
        //            // رفع الملف والحصول على الـ URL
        //            var uploadResult = await UploadFileAsync(MediaFile);
        //            if (!uploadResult.IsSuccess)
        //            {
        //                TempData["ErrorMessage"] = uploadResult.Message;
        //                return RedirectToAction("Index"); // أو أي action مناسب
        //            }
        //            mediaUrl = uploadResult.Data;
        //        }
        //        else if (!string.IsNullOrEmpty(Url))
        //        {
        //            // استخدام الرابط المباشر (للفيديو)
        //            mediaUrl = Url;
        //        }
        //        else
        //        {
        //            TempData["ErrorMessage"] = "يجب رفع صورة أو إدخال رابط فيديو";
        //            return RedirectToAction("Index"); // أو أي action مناسب
        //        }

        //        // إنشاء الـ DTO
        //        var createDto = new CreateMediaDto
        //        {
        //            Url = mediaUrl,
        //            ThumbnailUrl = ThumbnailUrl,
        //            Caption = Caption,
        //            DisplayOrder = DisplayOrder,
        //            Type = Type
        //        };

        //        // إضافة الوسائط إلى الألبوم
        //        var result = await _mediaService.AddMediaToAlbumAsync(albumId, createDto);

        //        if (result.IsSuccess)
        //        {
        //            TempData["SuccessMessage"] = "تم إضافة الوسائط بنجاح";
        //            return RedirectToAction("Details", new { id = albumId }); // أو أي action مناسب
        //        }

        //        TempData["ErrorMessage"] = result.Message;
        //        return RedirectToAction("Index"); // أو أي action مناسب
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error adding media to album {AlbumId}", albumId);
        //        TempData["ErrorMessage"] = "حدث خطأ أثناء إضافة الوسائط";
        //        return RedirectToAction("Index"); // أو أي action مناسب
        //    }
        //}
        //// POST: Admin/Media/AddMediaToAlbum (Ajax)
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddMediaToAlbum(int albumId, CreateMediaDto createDto)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return Json(new { success = false, message = "بيانات غير صالحة" });
        //        }

        //        var result = await _mediaService.AddMediaToAlbumAsync(albumId, createDto);

        //        if (result.IsSuccess)
        //        {
        //            return Json(new { success = true, message = "تم إضافة الوسائط بنجاح", mediaId = result.Data });
        //        }

        //        return Json(new { success = false, message = result.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error adding media to album ID: {AlbumId}", albumId);
        //        return Json(new { success = false, message = "حدث خطأ أثناء إضافة الوسائط" });
        //    }
        //}

        // POST: Admin/Media/AddMedia/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Media.Upload)]

        public async Task<IActionResult> AddMedia(int id, CreateMediaDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.AlbumId = id;
                    return View(createDto);
                }

                var result = await _mediaService.AddMediaToAlbumAsync(id, createDto);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم إضافة الوسائط بنجاح";
                    return RedirectToAction(nameof(Album), new { id });
                }

                TempData["Error"] = result.Message;
                ViewBag.AlbumId = id;
                return View(createDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding media to album ID: {AlbumId}", id);
                TempData["Error"] = "حدث خطأ أثناء إضافة الوسائط";
                ViewBag.AlbumId = id;
                return View(createDto);
            }
        }

        // POST: Admin/Media/DeleteAlbum/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Media.Delete)]

        public async Task<IActionResult> DeleteAlbum(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["Error"] = "معرف الألبوم غير صالح";
                    return RedirectToAction(nameof(Index));
                }

                var result = await _mediaService.DeleteAlbumAsync(id);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم حذف الألبوم بنجاح";
                }
                else
                {
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting album with ID: {AlbumId}", id);
                TempData["Error"] = "حدث خطأ أثناء حذف الألبوم";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/Media/DeleteMedia/5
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

                var result = await _mediaService.DeleteMediaAsync(mediaId);

                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم حذف الوسائط بنجاح";
                }
                else
                {
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction(nameof(Album), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting media ID: {MediaId} from album ID: {AlbumId}", mediaId, id);
                TempData["Error"] = "حدث خطأ أثناء حذف الوسائط";
                return RedirectToAction(nameof(Album), new { id });
            }
        }

        //// POST: Admin/Media/ToggleAlbumStatus/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> ToggleAlbumStatus(int id)
        //{
        //    try
        //    {
        //        if (id <= 0)
        //        {
        //            TempData["Error"] = "معرف الألبوم غير صالح";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        var result = await _mediaService.ToggleAlbumStatusAsync(id);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = "تم تغيير حالة الألبوم بنجاح";
        //        }
        //        else
        //        {
        //            TempData["Error"] = result.Message;
        //        }

        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error toggling album status for ID: {AlbumId}", id);
        //        TempData["Error"] = "حدث خطأ أثناء تغيير حالة الألبوم";
        //        return RedirectToAction(nameof(Index));
        //    }
        //}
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
                var fileName = $"cover_{Guid.NewGuid()}{fileExtension}";

                // المسار لحفظ الملف
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "covers");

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
                var imageUrl = $"/uploads/covers/{fileName}";

                return Json(new { success = true, imageUrl = imageUrl, message = "تم رفع الصورة بنجاح" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading cover image");
                return Json(new { success = false, message = "حدث خطأ أثناء رفع الصورة" });
            }
        }
        private List<SelectListItem> GetMediaTypeSelectList()
        {
            return Enum.GetValues(typeof(MediaType))
                .Cast<MediaType>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.ToString()
                })
                .ToList();
        }
    }
}

















    //[Area("Admin")]
    //public class MediaController : Controller
    //{
    //    private readonly IMediaService _mediaService;
    //    private readonly IMapper _mapper;
    //    private readonly ILogger<MediaController> _logger;

    //    public MediaController(
    //        IMediaService mediaService,
    //        IMapper mapper,
    //        ILogger<MediaController> logger)
    //    {
    //        _mediaService = mediaService;
    //        _mapper = mapper;
    //        _logger = logger;
    //    }

    //    // GET: Admin/Media
    //    public async Task<IActionResult> Index(MediaType? type = null)
    //    {
    //        try
    //        {
    //            List<MediaAlbumDto> albums;

    //            if (type.HasValue)
    //            {
    //                albums = await _mediaService.GetAllAlbumsByTypeAsync(type.Value);
    //            }
    //            else
    //            {
    //                // جلب جميع الألبومات النشطة
    //                var imageAlbums = await _mediaService.GetActiveAlbumsByTypeAsync(MediaType.Image);
    //                var videoAlbums = await _mediaService.GetActiveAlbumsByTypeAsync(MediaType.Video);
    //                albums = imageAlbums.Concat(videoAlbums).ToList();
    //            }

    //            ViewBag.MediaTypes = GetMediaTypeSelectList();
    //            ViewBag.SelectedMediaType = type;

    //            return View(albums);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error retrieving media albums for index page");
    //            TempData["Error"] = "حدث خطأ أثناء جلب البيانات";
    //            return View(new List<MediaAlbumDto>());
    //        }
    //    }

    //    // GET: Admin/Media/Album/5
    //    public async Task<IActionResult> Album(int id)
    //    {
    //        try
    //        {
    //            var album = await _mediaService.GetAlbumWithMediaAsync(id);
    //            if (album == null)
    //            {
    //                TempData["Error"] = "الألبوم غير موجود";
    //                return RedirectToAction(nameof(Index));
    //            }

    //            ViewBag.AlbumId = id;
    //            ViewBag.AlbumTitle = $"{album.Type} Album";
    //            return View(album.MediaItems ?? new List<MediaDto>());
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error loading media for album ID: {AlbumId}", id);
    //            TempData["Error"] = "حدث خطأ أثناء تحميل الوسائط";
    //            return RedirectToAction(nameof(Index));
    //        }
    //    }

    //    // GET: Admin/Media/CreateAlbum
    //    public IActionResult CreateAlbum()
    //    {
    //        try
    //        {
    //            var model = new CreateMediaAlbumDto
    //            {
    //                IsActive = true,
    //                AlbumDate = DateTime.Now,
    //                DisplayOrder = 0
    //            };

    //            ViewBag.MediaTypes = GetMediaTypeSelectList();
    //            return View(model);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error loading create album page");
    //            TempData["Error"] = "حدث خطأ أثناء تحميل الصفحة";
    //            return RedirectToAction(nameof(Index));
    //        }
    //    }

    //    // POST: Admin/Media/CreateAlbum
    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<IActionResult> CreateAlbum(CreateMediaAlbumDto createDto)
    //    {
    //        try
    //        {
    //            if (!ModelState.IsValid)
    //            {
    //                ViewBag.MediaTypes = GetMediaTypeSelectList();
    //                return View(createDto);
    //            }

    //            var result = await _mediaService.CreateAlbumAsync(createDto);

    //            if (result.IsSuccess)
    //            {
    //                TempData["Success"] = "تم إنشاء الألبوم بنجاح";
    //                return RedirectToAction(nameof(Index));
    //            }

    //            TempData["Error"] = result.Message;
    //            ViewBag.MediaTypes = GetMediaTypeSelectList();
    //            return View(createDto);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error creating album");
    //            TempData["Error"] = "حدث خطأ أثناء إنشاء الألبوم";
    //            ViewBag.MediaTypes = GetMediaTypeSelectList();
    //            return View(createDto);
    //        }
    //    }

    //    // GET: Admin/Media/EditAlbum/5
    //    public async Task<IActionResult> EditAlbum(int id)
    //    {
    //        try
    //        {
    //            var album = await _mediaService.GetAlbumWithMediaAsync(id);
    //            if (album == null)
    //            {
    //                TempData["Error"] = "الألبوم غير موجود";
    //                return RedirectToAction(nameof(Index));
    //            }

    //            var updateDto = new UpdateMediaAlbumDto
    //            {
    //                CoverImageUrl = album.CoverImageUrl,
    //                AlbumDate = album.AlbumDate,
    //                Type = album.Type,
    //                IsActive = album.IsActive,
    //                DisplayOrder = album.DisplayOrder
    //            };

    //            ViewBag.MediaTypes = GetMediaTypeSelectList();
    //            ViewBag.AlbumId = id;
    //            return View(updateDto);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error loading edit album page for ID: {AlbumId}", id);
    //            TempData["Error"] = "حدث خطأ أثناء تحميل الصفحة";
    //            return RedirectToAction(nameof(Index));
    //        }
    //    }

    //    // POST: Admin/Media/EditAlbum/5
    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<IActionResult> EditAlbum(int id, UpdateMediaAlbumDto updateDto)
    //    {
    //        try
    //        {
    //            if (id <= 0)
    //            {
    //                TempData["Error"] = "معرف الألبوم غير صالح";
    //                return RedirectToAction(nameof(Index));
    //            }

    //            if (!ModelState.IsValid)
    //            {
    //                ViewBag.MediaTypes = GetMediaTypeSelectList();
    //                ViewBag.AlbumId = id;
    //                return View(updateDto);
    //            }

    //            var result = await _mediaService.UpdateAlbumAsync(id, updateDto);

    //            if (result.IsSuccess)
    //            {
    //                TempData["Success"] = "تم تحديث الألبوم بنجاح";
    //                return RedirectToAction(nameof(Index));
    //            }

    //            TempData["Error"] = result.Message;
    //            ViewBag.MediaTypes = GetMediaTypeSelectList();
    //            ViewBag.AlbumId = id;
    //            return View(updateDto);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error updating album with ID: {AlbumId}", id);
    //            TempData["Error"] = "حدث خطأ أثناء تحديث الألبوم";
    //            ViewBag.MediaTypes = GetMediaTypeSelectList();
    //            ViewBag.AlbumId = id;
    //            return View(updateDto);
    //        }
    //    }

    //    // GET: Admin/Media/AddMedia/5
    //    public async Task<IActionResult> AddMedia(int id)
    //    {
    //        try
    //        {
    //            var album = await _mediaService.GetAlbumWithMediaAsync(id);
    //            if (album == null)
    //            {
    //                TempData["Error"] = "الألبوم غير موجود";
    //                return RedirectToAction(nameof(Index));
    //            }

    //            var createDto = new CreateMediaDto
    //            {
    //                Type = album.Type,
    //                DisplayOrder = (album.MediaItems?.Count ?? 0) + 1
    //            };

    //            ViewBag.AlbumId = id;
    //            ViewBag.AlbumTitle = $"{album.Type} Album";
    //            return View(createDto);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error loading add media page for album ID: {AlbumId}", id);
    //            TempData["Error"] = "حدث خطأ أثناء تحميل الصفحة";
    //            return RedirectToAction(nameof(Index));
    //        }
    //    }

    //    // POST: Admin/Media/AddMedia/5
    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<IActionResult> AddMedia(int id, CreateMediaDto createDto)
    //    {
    //        try
    //        {
    //            if (!ModelState.IsValid)
    //            {
    //                ViewBag.AlbumId = id;
    //                return View(createDto);
    //            }

    //            var result = await _mediaService.AddMediaToAlbumAsync(id, createDto);

    //            if (result.IsSuccess)
    //            {
    //                TempData["Success"] = "تم إضافة الوسائط بنجاح";
    //                return RedirectToAction(nameof(Album), new { id });
    //            }

    //            TempData["Error"] = result.Message;
    //            ViewBag.AlbumId = id;
    //            return View(createDto);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error adding media to album ID: {AlbumId}", id);
    //            TempData["Error"] = "حدث خطأ أثناء إضافة الوسائط";
    //            ViewBag.AlbumId = id;
    //            return View(createDto);
    //        }
    //    }

    //    // POST: Admin/Media/DeleteAlbum/5
    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<IActionResult> DeleteAlbum(int id)
    //    {
    //        try
    //        {
    //            if (id <= 0)
    //            {
    //                TempData["Error"] = "معرف الألبوم غير صالح";
    //                return RedirectToAction(nameof(Index));
    //            }

    //            var result = await _mediaService.DeleteAlbumAsync(id);

    //            if (result.IsSuccess)
    //            {
    //                TempData["Success"] = "تم حذف الألبوم بنجاح";
    //            }
    //            else
    //            {
    //                TempData["Error"] = result.Message;
    //            }

    //            return RedirectToAction(nameof(Index));
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error deleting album with ID: {AlbumId}", id);
    //            TempData["Error"] = "حدث خطأ أثناء حذف الألبوم";
    //            return RedirectToAction(nameof(Index));
    //        }
    //    }

    //    // POST: Admin/Media/DeleteMedia/5
    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<IActionResult> DeleteMedia(int id, int mediaId)
    //    {
    //        try
    //        {
    //            if (id <= 0 || mediaId <= 0)
    //            {
    //                TempData["Error"] = "معرف غير صالح";
    //                return RedirectToAction(nameof(Album), new { id });
    //            }

    //            var result = await _mediaService.DeleteMediaAsync(mediaId);

    //            if (result.IsSuccess)
    //            {
    //                TempData["Success"] = "تم حذف الوسائط بنجاح";
    //            }
    //            else
    //            {
    //                TempData["Error"] = result.Message;
    //            }

    //            return RedirectToAction(nameof(Album), new { id });
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error deleting media ID: {MediaId} from album ID: {AlbumId}", mediaId, id);
    //            TempData["Error"] = "حدث خطأ أثناء حذف الوسائط";
    //            return RedirectToAction(nameof(Album), new { id });
    //        }
    //    }

    //    // POST: Admin/Media/ToggleAlbumStatus/5
    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<IActionResult> ToggleAlbumStatus(int id)
    //    {
    //        try
    //        {
    //            if (id <= 0)
    //            {
    //                TempData["Error"] = "معرف الألبوم غير صالح";
    //                return RedirectToAction(nameof(Index));
    //            }

    //            var result = await _mediaService.ToggleAlbumStatusAsync(id);

    //            if (result.IsSuccess)
    //            {
    //                TempData["Success"] = "تم تغيير حالة الألبوم بنجاح";
    //            }
    //            else
    //            {
    //                TempData["Error"] = result.Message;
    //            }

    //            return RedirectToAction(nameof(Index));
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "Error toggling album status for ID: {AlbumId}", id);
    //            TempData["Error"] = "حدث خطأ أثناء تغيير حالة الألبوم";
    //            return RedirectToAction(nameof(Index));
    //        }
    //    }

    //    private List<SelectListItem> GetMediaTypeSelectList()
    //    {
    //        return Enum.GetValues(typeof(MediaType))
    //            .Cast<MediaType>()
    //            .Select(e => new SelectListItem
    //            {
    //                Value = e.ToString(),
    //                Text = e.ToString()
    //            })
    //            .ToList();
    //    }
    //}

