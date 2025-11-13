using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.Sections;
using FClub.Areas.Admin.VM;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.News;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FClub.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class NewsController : Controller
    {
        private readonly INewsService _newsService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<NewsController> _logger;
        private readonly IMapper _mapper;

        public NewsController(
            IMapper mapper,
            INewsService newsService,
            IWebHostEnvironment webHostEnvironment,
            ILogger<NewsController> logger)
        {
            _mapper = mapper;
            _newsService = newsService;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        // GET: Admin/Sections/News
        //public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string? filter = null)
        //{
        //    try
        //    {
        //        var result = await _newsService.GetSectionsAsync(SectionType.News,null,null,page, pageSize);
        //        PageResult<SectionDto> viewmodel = new PageResult<SectionDto();
        //        if (result != null)
        //        {
        //            var viewmodel = new PagedResult<SectionDto>
        //            {
        //                Items = result.Data.Items,
        //                PageNumber = result.Data.PageNumber,
        //                PageSize = result.Data.PageSize,
        //                TotalCount = result.Data.TotalCount


        //            };

        //        }


        //        return View(viewmodel ?? new PagedResult<SectionDto>());
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading news for admin");
        //        TempData["Error"] = "حدث خطأ أثناء تحميل الأخبار";
        //        return View( new PagedResult<SectionDto>());
        //    }
        //}
        [Authorize(Policy = Policies.News.View)]

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? filter = null)
        {
            try
            {
                var result = await _newsService.GetSectionsAsync(SectionType.News, null, null, pageNumber, pageSize);

                // إنشاء ViewModel مبدئي فارغ
                var viewModel = new PagedResult<SectionDto>
                {
                    Items = new List<SectionDto>(),
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = 0
                };

                // التحقق من نجاح العملية ووجود بيانات
                if (result != null && result.IsSuccess && result.Data != null)
                {
                    viewModel = new PagedResult<SectionDto>
                    {
                        Items = result.Data.Items ?? new List<SectionDto>(),
                        PageNumber = result.Data.PageNumber,
                        PageSize = result.Data.PageSize,
                        TotalCount = result.Data.TotalCount
                    };
                }
                else
                {
                    _logger.LogWarning("فشل في جلب الأخبار: {Message}", result?.Message);
                    TempData["Warning"] = "لم يتم العثور على بيانات للأخبار.";
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء تحميل الأخبار في لوحة التحكم");
                TempData["Error"] = "حدث خطأ أثناء تحميل الأخبار.";
                return View(new PagedResult<SectionDto>());
            }
        }


        //// POST: Admin/Sections/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    try
        //    {
        //        var result = await _newsService.DeleteSectionAsync(id);
        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = "تم حذف الخبر بنجاح";
        //        }
        //        else
        //        {
        //            TempData["Error"] = result.Message;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error deleting news");
        //        TempData["Error"] = "حدث خطأ أثناء حذف الخبر";
        //    }
        //    return RedirectToAction(nameof(Index));
        //}
        // GET: Admin/Sections/Create

        // GET: Admin/News/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/News/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.News.Create)]

        public async Task<IActionResult> Create(CreateNewsDto createDto, IFormFile imageFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Handle image upload
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var imageUrl = await UploadFileAsync(imageFile);
                        createDto.ImageUrl = imageUrl.Data;
                    }

                    var result = await _newsService.CreateNewsSectionAsync(createDto);

                    if (result.IsSuccess)
                    {
                        TempData["Success"] = "NewsCreatedSuccessfully";
                        return RedirectToAction(nameof(Index));
                    }

                    TempData["Error"] = result.Message;
                    ModelState.AddModelError("", result.Message);
                }

                return View(createDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating news");
                TempData["Error"] = "ErrorCreatingNews";
                return View(createDto);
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

        // GET: Admin/News/Edit/5
        [Authorize(Policy = Policies.News.Edit)]

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var sectionDto = await _newsService.GetNewsByIdForAdminAsync(id);
                if (sectionDto == null)
                {
                    TempData["Error"] = "NewsNotFound";
                    return RedirectToAction(nameof(Index));
                }

                // Map SectionDto to UpdateSectionDto
                var updateDto = _mapper.Map<UpdateSectionDto>(sectionDto);

                // لا حاجة لحفظ معرفات الترجمات لأنها ستُستبدل كلياً
                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading news for edit");
                TempData["Error"] = "ErrorLoadingNews";
                return RedirectToAction(nameof(Index));
            }
        }

        //// POST: Admin/News/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, UpdateSectionDto updateDto, IFormFile? imageFile, bool removeImage = false)
        //{
        //    try
        //    {
        //        if (id == 0)
        //        {
        //            return NotFound();
        //        }

        //        if (ModelState.IsValid)
        //        {
        //            // Handle image upload/removal
        //            if (imageFile != null && imageFile.Length > 0)
        //            {
        //                // Upload new image
        //                var imageUrl = await UploadFileAsync(imageFile);
        //                updateDto.ImageUrl = imageUrl.Data;
        //            }
        //            else if (removeImage)
        //            {
        //                // Remove existing image
        //                updateDto.ImageUrl = null;
        //            }
        //            // If no new image and not removing, keep the existing image URL

        //            var result = await _newsService.UpdateSectionAsync(id, updateDto);

        //            if (result.IsSuccess)
        //            {
        //                TempData["Success"] = "NewsUpdatedSuccessfully";
        //                return RedirectToAction(nameof(Index));
        //            }

        //            TempData["Error"] = result.Message;
        //            ModelState.AddModelError("", result.Message);
        //        }

        //        return View(updateDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating news");
        //        TempData["Error"] ="ErrorUpdatingNews";
        //        return View(updateDto);
        //    }
        //}
        // POST: Admin/News/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.News.Edit)]

        public async Task<IActionResult> Edit(int id, UpdateSectionDto updateDto, IFormFile? imageFile, bool removeImage = false)
        {
            try
            {
                if (id == 0)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    // الحصول على البيانات الحالية أولاً للحفاظ على الصورة
                    var currentSection = await _newsService.GetNewsByIdAsync(id);
                    if (currentSection!=null)
                    {
                        // الحفاظ على رابط الصورة الحالي افتراضياً
                        updateDto.ImageUrl = currentSection.ImageUrl;

                        // Handle image upload/removal
                        if (imageFile != null && imageFile.Length > 0)
                        {
                            // Upload new image
                            var imageUrl = await UploadFileAsync(imageFile);
                            if (imageUrl.IsSuccess)
                            {
                                updateDto.ImageUrl = imageUrl.Data;
                            }
                            else
                            {
                                // إذا فشل رفع الصورة، نحتفظ بالصورة الحالية
                                TempData["Error"] = "Failed to upload image, but other changes were saved";
                            }
                        }
                        else if (removeImage)
                        {
                            // Remove existing image
                            updateDto.ImageUrl = null;
                        }
                        // إذا لم يتم رفع صورة جديدة ولم يتم طلب الإزالة، يبقى ImageUrl كما هو (الصورة الحالية)
                    }

                    var result = await _newsService.UpdateSectionAsync(id, updateDto);

                    if (result.IsSuccess)
                    {
                        TempData["Success"] = "NewsUpdatedSuccessfully";
                        return RedirectToAction(nameof(Index));
                    }

                    TempData["Error"] = result.Message;
                    ModelState.AddModelError("", result.Message);
                }

                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating news");
                TempData["Error"] = "ErrorUpdatingNews";
                return View(updateDto);
            }
        }

        // POST: Admin/News/Delete/5
        [HttpPost]
        [Authorize(Policy = Policies.News.Delete)]

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _newsService.DeleteSectionAsync(id);
                if (result.IsSuccess)
                {
                    TempData["Success"] = "NewsDeletedSuccessfully";
                }
                else
                {
                    TempData["Error"] = result.Message;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting news");
                TempData["Error"] = "ErrorDeletingNews";
            }
            return RedirectToAction(nameof(Index));
        }
        //// GET: Admin/Sections/Edit/5
        //public async Task<IActionResult> Edit(int id)
        //{
        //    try
        //    {
        //        var result = await _newsService.GetNewsByIdAsync(id);
        //        if (result==null)
        //        {
        //            TempData["Error"] = "Not Found";
        //            return RedirectToAction(nameof(Index));
        //        }
        //        return View(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading news for edit");
        //        TempData["Error"] = "حدث خطأ أثناء تحميل الخبر";
        //        return RedirectToAction(nameof(Index));
        //    }
        //}

        //// POST: Admin/Sections/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, UpdateSectionDto model)
        //{
        //    try
        //    {
        //        if (id!=0)
        //        {
        //            return NotFound();
        //        }

        //        if (ModelState.IsValid)
        //        {
        //            var result = await _newsService.UpdateSectionAsync(id,model);
        //            if (result.IsSuccess)
        //            {
        //                TempData["Success"] = "تم تعديل الخبر بنجاح";
        //                return RedirectToAction(nameof(Index));
        //            }
        //            TempData["Error"] = result.Message;
        //        }
        //        return View(model);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating news");
        //        TempData["Error"] = "حدث خطأ أثناء تعديل الخبر";
        //        return View(model);
        //    }
        //}
        //// GET: عرض تفاصيل خبر
        //[AllowAnonymous]
        //public async Task<IActionResult> Details(int id)
        //{
        //    try
        //    {
        //        var result = await _newsService.GetNewsByIdAsync(id);

        //        if (!result.IsSuccess || result.Data == null)
        //        {
        //            TempData["Error"] = "الخبر غير موجود";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        var news = result.Data;
        //        var viewModel = new NewsViewModel
        //        {
        //            Id = news.Id,
        //            Title = news.Title,
        //            Description = news.Description,
        //            Content = news.Content,
        //            ImageUrl = news.ImageUrl,
        //            PublishDate = news.PublishDate,
        //            IsActive = news.IsActive,
        //            CreatedAt = news.CreatedAt,
        //            UpdatedAt = news.UpdatedAt
        //        };

        //        return View(viewModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading news details for ID: {NewsId}", id);
        //        TempData["Error"] = "حدث خطأ في تحميل تفاصيل الخبر";
        //        return RedirectToAction(nameof(Index));
        //    }
        //}

        //// GET: نموذج إنشاء خبر جديد
        //[Authorize(Roles = "Admin,Editor")]
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //// POST: إنشاء خبر جديد
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //[Authorize(Roles = "Admin,Editor")]
        //public async Task<IActionResult> Create(NewsViewModel model)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return View(model);
        //        }

        //        // معالجة رفع الصورة
        //        string imageUrl = null;
        //        if (model.ImageFile != null && model.ImageFile.Length > 0)
        //        {
        //            imageUrl = await SaveImageAsync(model.ImageFile);
        //        }

        //        var createDto = new CreateNewsDto
        //        {
        //            Title = model.Title,
        //            Description = model.Description,
        //            Content = model.Content,
        //            ImageUrl = imageUrl,
        //            IsActive = model.IsActive,
        //            PublishDate = model.PublishDate
        //        };

        //        var result = await _newsService.CreateNewsAsync(createDto);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = "تم إنشاء الخبر بنجاح";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        TempData["Error"] = result.Message;
        //        return View(model);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error creating news");
        //        TempData["Error"] = "حدث خطأ أثناء إنشاء الخبر";
        //        return View(model);
        //    }
        //}

        //// GET: نموذج تعديل خبر
        //[Authorize(Roles = "Admin,Editor")]
        //public async Task<IActionResult> Edit(int id)
        //{
        //    try
        //    {
        //        var result = await _newsService.GetNewsByIdAsync(id);

        //        if (!result.IsSuccess || result.Data == null)
        //        {
        //            TempData["Error"] = "الخبر غير موجود";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        var news = result.Data;
        //        var viewModel = new NewsViewModel
        //        {
        //            Id = news.Id,
        //            Title = news.Title,
        //            Description = news.Description,
        //            Content = news.Content,
        //            ImageUrl = news.ImageUrl,
        //            PublishDate = news.PublishDate,
        //            IsActive = news.IsActive
        //        };

        //        return View(viewModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading news for edit ID: {NewsId}", id);
        //        TempData["Error"] = "حدث خطأ في تحميل الخبر للتعديل";
        //        return RedirectToAction(nameof(Index));
        //    }
        //}

        //// POST: تعديل خبر
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //[Authorize(Roles = "Admin,Editor")]
        //public async Task<IActionResult> Edit(int id, NewsViewModel model)
        //{
        //    try
        //    {
        //        if (id != model.Id)
        //        {
        //            TempData["Error"] = "معرف الخبر غير متطابق";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        if (!ModelState.IsValid)
        //        {
        //            return View(model);
        //        }

        //        // معالجة رفع الصورة إذا تم اختيار صورة جديدة
        //        string imageUrl = model.ImageUrl;
        //        if (model.ImageFile != null && model.ImageFile.Length > 0)
        //        {
        //            // حذف الصورة القديمة إذا كانت موجودة
        //            if (!string.IsNullOrEmpty(model.ImageUrl))
        //            {
        //                DeleteImage(model.ImageUrl);
        //            }
        //            imageUrl = await SaveImageAsync(model.ImageFile);
        //        }

        //        var updateDto = new UpdateNewsDto
        //        {
        //            Title = model.Title,
        //            Description = model.Description,
        //            Content = model.Content,
        //            ImageUrl = imageUrl,
        //            IsActive = model.IsActive,
        //            PublishDate = model.PublishDate
        //        };

        //        var result = await _newsService.UpdateNewsAsync(id, updateDto);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = "تم تعديل الخبر بنجاح";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        TempData["Error"] = result.Message;
        //        return View(model);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating news ID: {NewsId}", id);
        //        TempData["Error"] = "حدث خطأ أثناء تعديل الخبر";
        //        return View(model);
        //    }
        //}

        //// GET: تأكيد حذف خبر
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    try
        //    {
        //        var result = await _newsService.GetNewsByIdAsync(id);

        //        if (!result.IsSuccess || result.Data == null)
        //        {
        //            TempData["Error"] = "الخبر غير موجود";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        var news = result.Data;
        //        var viewModel = new NewsViewModel
        //        {
        //            Id = news.Id,
        //            Title = news.Title,
        //            Description = news.Description,
        //            ImageUrl = news.ImageUrl,
        //            PublishDate = news.PublishDate
        //        };

        //        return View(viewModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading news for delete ID: {NewsId}", id);
        //        TempData["Error"] = "حدث خطأ في تحميل الخبر للحذف";
        //        return RedirectToAction(nameof(Index));
        //    }
        //}

        //// POST: حذف خبر
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    try
        //    {
        //        // الحصول على بيانات الخبر أولاً لحذف الصورة
        //        var newsResult = await _newsService.GetNewsByIdAsync(id);
        //        if (newsResult.IsSuccess && newsResult.Data != null && !string.IsNullOrEmpty(newsResult.Data.ImageUrl))
        //        {
        //            DeleteImage(newsResult.Data.ImageUrl);
        //        }

        //        var result = await _newsService.DeleteNewsAsync(id);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = "تم حذف الخبر بنجاح";
        //        }
        //        else
        //        {
        //            TempData["Error"] = result.Message;
        //        }

        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error deleting news ID: {NewsId}", id);
        //        TempData["Error"] = "حدث خطأ أثناء حذف الخبر";
        //        return RedirectToAction(nameof(Index));
        //    }
        //}

        //// AJAX: تغيير حالة الخبر (مفعل/غير مفعل)
        //[HttpPost]
        //[Authorize(Roles = "Admin,Editor")]
        //public async Task<JsonResult> ToggleStatus(int id)
        //{
        //    try
        //    {
        //        var result = await _newsService.ToggleNewsStatusAsync(id);

        //        return Json(new
        //        {
        //            success = result.IsSuccess,
        //            message = result.Message,
        //            isActive = result.Data
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error toggling news status ID: {NewsId}", id);
        //        return Json(new { success = false, message = "حدث خطأ أثناء تغيير الحالة" });
        //    }
        //}

        //#region Private Methods

        //private async Task<string> SaveImageAsync(IFormFile imageFile)
        //{
        //    if (imageFile == null || imageFile.Length == 0)
        //        return null;

        //    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "news");
        //    if (!Directory.Exists(uploadsFolder))
        //    {
        //        Directory.CreateDirectory(uploadsFolder);
        //    }

        //    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
        //    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        //    using (var fileStream = new FileStream(filePath, FileMode.Create))
        //    {
        //        await imageFile.CopyToAsync(fileStream);
        //    }

        //    return $"/images/news/{uniqueFileName}";
        //}

        //private void DeleteImage(string imageUrl)
        //{
        //    if (string.IsNullOrEmpty(imageUrl))
        //        return;

        //    try
        //    {
        //        var fileName = Path.GetFileName(imageUrl);
        //        var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "news", fileName);

        //        if (System.IO.File.Exists(imagePath))
        //        {
        //            System.IO.File.Delete(imagePath);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error deleting image: {ImageUrl}", imageUrl);
        //    }
        //}

        //#endregion
    }
}

