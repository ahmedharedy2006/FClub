//using AutoMapper;
//using FClub.Application.Common;
//using FClub.Application.Contracts.Interfaces;
//using FClub.Domain.DTOS.Course;
//using FClub.Domain.DTOS.MediaCenter;
//using FClub.Domain.Enums;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;

//namespace FClub.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    [Authorize]
//    public class CoursesController : Controller
//    {
//        private readonly ICourseService _courseService;
//        private readonly IWebHostEnvironment _webHostEnvironment;
//        private readonly ILogger<CoursesController> _logger;
//        private readonly IMapper _mapper;

//        public CoursesController(
//            IMapper mapper,
//            ICourseService courseService,
//            IWebHostEnvironment webHostEnvironment,
//            ILogger<CoursesController> logger)
//        {
//            _mapper = mapper;
//            _courseService = courseService;
//            _webHostEnvironment = webHostEnvironment;
//            _logger = logger;
//        }

//        // GET: Admin/Courses
//        // GET: Admin/Courses
//        [Authorize(Policy = Policies.Course.View)]

//        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string? filter = null)
//        {
//            try
//            {
//                var result = await _courseService.GetAllCoursesForAdminAsync(page, pageSize, filter);



//                return View(result??new PagedResult<CourseDto>());
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error loading paged courses for admin");
//                TempData["Error"] = "حدث خطأ أثناء تحميل الدورات.";
//                return View(new CourseListViewModel());
//            }
//        }


//        // GET: Admin/Courses/Create
//        [Authorize(Policy = Policies.Course.Create)]

//        public IActionResult Create()
//        {
//            var createDto = new CreateCourseDto();
//            return View(createDto);
//        }

//        // POST: Admin/Courses/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [Authorize(Policy = Policies.Course.Create)]

//        public async Task<IActionResult> Create(CreateCourseDto createDto, IFormFile? attachmentFile)
//        {
//            string? uploadedFilePath = null;

//            try
//            {
//                if (ModelState.IsValid)
//                {
//                    // رفع الملف إن وُجد
//                    if (attachmentFile != null && attachmentFile.Length > 0)
//                    {
//                        var attachmentResult = await UploadAttachmentAsync(attachmentFile);
//                        if (attachmentResult.IsSuccess)
//                        {
//                            createDto.AttachmentPath = attachmentResult.Data;
//                            uploadedFilePath = attachmentResult.Data;
//                        }
//                        else
//                        {
//                            TempData["Error"] = attachmentResult.Message;
//                            ModelState.AddModelError("AttachmentFile", attachmentResult.Message);
//                            return View(createDto);
//                        }
//                    }

//                    // محاولة إنشاء الدورة
//                    var result = await _courseService.CreateCourseAsync(createDto);

//                    if (result.IsSuccess)
//                    {
//                        TempData["Success"] = "تم إنشاء الدورة بنجاح";
//                        return RedirectToAction(nameof(Index));
//                    }

//                    // فشل الإنشاء → حذف الملف المرفوع
//                    if (!string.IsNullOrEmpty(uploadedFilePath))
//                    {
//                        DeleteAttachmentFile(uploadedFilePath);
//                    }

//                    TempData["Error"] = result.Message;

//                    // إضافة أخطاء الخدمة إلى ModelState
//                    foreach (var error in result.Errors)
//                    {
//                        ModelState.AddModelError("", error);
//                    }
//                }

//                return View(createDto);
//            }
//            catch (Exception ex)
//            {
//                if (!string.IsNullOrEmpty(uploadedFilePath))
//                {
//                    DeleteAttachmentFile(uploadedFilePath);
//                }

//                _logger.LogError(ex, "Error creating course");
//                TempData["Error"] = "حدث خطأ أثناء إنشاء الدورة";
//                ModelState.AddModelError("", "حدث خطأ غير متوقع. الرجاء المحاولة مرة أخرى.");
//                return View(createDto);
//            }
//        }

//        // GET: Admin/Courses/Edit/5
//        [Authorize(Policy = Policies.Course.Edit)]

//        public async Task<IActionResult> Edit(int id)
//        {
//            try
//            {
//                var courseDto = await _courseService.GetCourseByIdForAdminAsync(id);
//                if (courseDto == null)
//                {
//                    TempData["Error"] = "الدورة غير موجودة";
//                    return RedirectToAction(nameof(Index));
//                }

//                // الحصول على وسائط الدورة
//                var mediaResult = await _courseService.GetCourseMediaAsync(id);
//                if (mediaResult.IsSuccess)
//                {
//                    ViewBag.CourseMedia = mediaResult.Data;
//                }
//                else
//                {
//                    _logger.LogWarning("Failed to get course media for course {CourseId}: {Message}", id, mediaResult.Message);
//                    ViewBag.CourseMedia = new List<MediaDto>();
//                }

//                // التحويل اليدوي من CourseDto إلى UpdateCourseDto
//                var updateDto = new UpdateCourseDto
//                {
//                    Specialization = courseDto.Specialization,
//                    CourseTitle = courseDto.CourseTitle,
//                    StartDate = courseDto.StartDate,
//                    EndDate = courseDto.EndDate,
//                    Location = courseDto.Location,
//                    Details = courseDto.Details,
//                    AttachmentPath = courseDto.AttachmentPath,
//                    Translations = courseDto.Translations.Select(t => new UpdateCourseTranslationDto
//                    {
//                        LanguageCode = t.LanguageCode,
//                        Title = t.Title,
//                        Description = t.Description
//                    }).ToList()
//                };

//                return View(updateDto);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error loading course for edit");
//                TempData["Error"] = "حدث خطأ أثناء تحميل الدورة";
//                return RedirectToAction(nameof(Index));
//            }
//        }

//        // POST: Admin/Courses/Edit/5
//        [HttpPost]
//        [Authorize(Policy = Policies.Course.Edit)]

//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, UpdateCourseDto updateDto, IFormFile? attachmentFile, List<IFormFile>? mediaFiles, bool removeAttachment = false)
//        {
//            try
//            {
//                _logger.LogInformation("=== Edit Course POST Started ===");

//                if (id <= 0)
//                {
//                    return NotFound();
//                }

//                // إعادة تحميل بيانات الوسائط في حالة فشل النموذج
//                var mediaResult = await _courseService.GetCourseMediaAsync(id);
//                ViewBag.CourseMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

//                if (!ModelState.IsValid)
//                {
//                    _logger.LogWarning("ModelState is invalid");
//                    ViewData["Error"] = "بيانات النموذج غير صالحة";
//                    return View(updateDto);
//                }

//                // الحصول على البيانات الحالية
//                var currentCourseResult = await _courseService.GetCourseByIdAsync(id);
//                if (currentCourseResult == null)
//                {
//                    ViewData["Error"] = "الدورة غير موجودة";
//                    return View(updateDto);
//                }

//                var currentCourse = currentCourseResult;
//                updateDto.AttachmentPath = currentCourse.AttachmentPath;

//                // Handle attachment upload/removal
//                if (removeAttachment && !string.IsNullOrEmpty(currentCourse.AttachmentPath))
//                {
//                    _logger.LogInformation("Removing existing attachment: {Path}", currentCourse.AttachmentPath);

//                    DeleteAttachmentFile(currentCourse.AttachmentPath);
//                    updateDto.AttachmentPath = null;

//                    ViewData["Success"] = "تم حذف المرفق بنجاح";

//                    // إذا كان هناك ملف جديد مرفوع، نرفعه
//                    if (attachmentFile != null && attachmentFile.Length > 0)
//                    {
//                        var attachmentResult = await UploadAttachmentAsync(attachmentFile);
//                        if (attachmentResult.IsSuccess)
//                        {
//                            updateDto.AttachmentPath = attachmentResult.Data;
//                            ViewData["Success"] = "تم استبدال المرفق بنجاح";
//                        }
//                        else
//                        {
//                            ViewData["Error"] = $"فشل رفع الملف المرفق الجديد: {attachmentResult.Message}";
//                        }
//                    }
//                }
//                else if (attachmentFile != null && attachmentFile.Length > 0)
//                {
//                    var attachmentResult = await UploadAttachmentAsync(attachmentFile);
//                    if (attachmentResult.IsSuccess)
//                    {
//                        updateDto.AttachmentPath = attachmentResult.Data;

//                        // حذف الملف القديم إذا كان موجوداً
//                        if (!string.IsNullOrEmpty(currentCourse.AttachmentPath))
//                        {
//                            DeleteAttachmentFile(currentCourse.AttachmentPath);
//                        }

//                        ViewData["Success"] = "تم تحديث المرفق بنجاح";
//                    }
//                    else
//                    {
//                        ViewData["Error"] = $"فشل رفع الملف المرفق: {attachmentResult.Message}";
//                    }
//                }

//                // Handle media files upload
//                if (mediaFiles != null && mediaFiles.Any(f => f.Length > 0))
//                {
//                    _logger.LogInformation("Processing {MediaFileCount} media files", mediaFiles.Count(f => f.Length > 0));

//                    // التحقق من الحد الأقصى للصور (4 صور)
//                    var currentMediaCount = ViewBag.CourseMedia != null ? ((List<MediaDto>)ViewBag.CourseMedia).Count : 0;
//                    var availableSlots = 4 - currentMediaCount;

//                    if (mediaFiles.Count(f => f.Length > 0) > availableSlots)
//                    {
//                        ViewData["Error"] = $"لا يمكن إضافة أكثر من {availableSlots} صورة. الحد الأقصى المسموح هو 4 صور للدورة.";
//                        return View(updateDto);
//                    }

//                    var mediaDtos = new List<CreateMediaDto>();
//                    var uploadedPaths = new List<string>();

//                    foreach (var file in mediaFiles.Where(f => f.Length > 0))
//                    {
//                        var uploadResult = await UploadMediaFileAsync(file);
//                        if (uploadResult.IsSuccess)
//                        {
//                            uploadedPaths.Add(uploadResult.Data);
//                            mediaDtos.Add(new CreateMediaDto
//                            {
//                                Url = uploadResult.Data,
//                                Type = MediaType.Image,
//                                Caption = Path.GetFileNameWithoutExtension(file.FileName),
//                                DisplayOrder = 0
//                            });
//                        }
//                        else
//                        {
//                            // فشل رفع أحد الملفات → حذف جميع الملفات المرفوعة
//                            await RollbackUploadedFilesAsync(uploadedPaths);
//                            ViewData["Error"] = $"فشل رفع الصور: {uploadResult.Message}";
//                            return View(updateDto);
//                        }
//                    }

//                    if (mediaDtos.Any())
//                    {
//                        var addMediaResult = await _courseService.AddMultipleMediaToCourseAsync(id, mediaDtos);
//                        if (!addMediaResult.IsSuccess)
//                        {
//                            await RollbackUploadedFilesAsync(uploadedPaths);
//                            ViewData["Error"] = $"فشل في إضافة الصور: {addMediaResult.Message}";
//                            return View(updateDto);
//                        }

//                        _logger.LogInformation("Successfully added {Count} media files to course", mediaDtos.Count);
//                    }
//                }

//                _logger.LogInformation("Calling UpdateCourseAsync...");

//                // تحديث الدورة
//                var result = await _courseService.UpdateCourseAsync(id, updateDto);

//                if (result.IsSuccess)
//                {
//                    TempData["Success"] = result.Message;
//                    return RedirectToAction(nameof(Index));
//                }

//                ViewData["Error"] = result.Message;
//                return View(updateDto);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error updating course {Id}", id);
//                ViewData["Error"] = "حدث خطأ غير متوقع أثناء تحديث الدورة";

//                var mediaResult = await _courseService.GetCourseMediaAsync(id);
//                ViewBag.CourseMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

//                return View(updateDto);
//            }
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [Authorize(Policy = Policies.Course.Edit)]

//        public async Task<IActionResult> AddMediaToCourse(int courseId, List<IFormFile> mediaFiles)
//        {
//            try
//            {
//                _logger.LogInformation("=== AddMediaToCourse Started ===");
//                _logger.LogInformation("CourseId: {CourseId}", courseId);
//                _logger.LogInformation("MediaFiles Count: {Count}", mediaFiles?.Count ?? 0);

//                if (courseId <= 0)
//                {
//                    _logger.LogWarning("Invalid course ID: {CourseId}", courseId);
//                    TempData["Error"] = "معرف الدورة غير صالح";
//                    return RedirectToAction(nameof(Edit), new { id = courseId });
//                }

//                if (mediaFiles == null)
//                {
//                    _logger.LogWarning("mediaFiles is NULL");
//                    TempData["Error"] = "لم يتم استلام أي ملفات";
//                    return RedirectToAction(nameof(Edit), new { id = courseId });
//                }

//                if (!mediaFiles.Any())
//                {
//                    _logger.LogWarning("mediaFiles is empty");
//                    TempData["Error"] = "لم يتم اختيار أي صور";
//                    return RedirectToAction(nameof(Edit), new { id = courseId });
//                }

//                _logger.LogInformation("Processing {FileCount} files", mediaFiles.Count);

//                var mediaDtos = new List<CreateMediaDto>();
//                var uploadedPaths = new List<string>();

//                // رفع الملفات
//                foreach (var file in mediaFiles)
//                {
//                    _logger.LogInformation("Processing file: {FileName}, Size: {Size}",
//                        file.FileName, file.Length);

//                    if (file != null && file.Length > 0)
//                    {
//                        var uploadResult = await UploadMediaFileAsync(file);
//                        if (uploadResult.IsSuccess)
//                        {
//                            _logger.LogInformation("File uploaded successfully: {Url}", uploadResult.Data);
//                            uploadedPaths.Add(uploadResult.Data);
//                            mediaDtos.Add(new CreateMediaDto
//                            {
//                                Url = uploadResult.Data,
//                                Type = MediaType.Image,
//                                Caption = Path.GetFileNameWithoutExtension(file.FileName),
//                                DisplayOrder = 0
//                            });
//                        }
//                        else
//                        {
//                            _logger.LogError("File upload failed: {Message}", uploadResult.Message);
//                            await RollbackUploadedFilesAsync(uploadedPaths);
//                            TempData["Error"] = uploadResult.Message;
//                            return RedirectToAction(nameof(Edit), new { id = courseId });
//                        }
//                    }
//                }

//                _logger.LogInformation("Calling AddMultipleMediaToCourseAsync with {Count} media items", mediaDtos.Count);

//                // إضافة الوسائط إلى قاعدة البيانات
//                var result = await _courseService.AddMultipleMediaToCourseAsync(courseId, mediaDtos);

//                if (result.IsSuccess)
//                {
//                    _logger.LogInformation("Media added successfully: {Message}", result.Message);
//                    TempData["Success"] = result.Message;
//                }
//                else
//                {
//                    _logger.LogError("Failed to add media: {Message}", result.Message);
//                    await RollbackUploadedFilesAsync(uploadedPaths);
//                    TempData["Error"] = result.Message;
//                }

//                return RedirectToAction(nameof(Edit), new { id = courseId });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error adding media to course {CourseId}", courseId);
//                TempData["Error"] = "حدث خطأ غير متوقع أثناء إضافة الصور";
//                return RedirectToAction(nameof(Edit), new { id = courseId });
//            }
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [Authorize(Policy = Policies.Course.Delete)]

//        public async Task<IActionResult> DeleteMediaFromCourse(int courseId, int mediaId)
//        {
//            try
//            {
//                _logger.LogDebug("Deleting media {MediaId} from course {CourseId}", mediaId, courseId);

//                if (courseId <= 0 || mediaId <= 0)
//                {
//                    TempData["Error"] = "معرف غير صالح";
//                    return RedirectToAction(nameof(Edit), new { id = courseId });
//                }

//                var result = await _courseService.DeleteMediaFromCourseAsync(mediaId);

//                if (result.IsSuccess)
//                {
//                    TempData["Success"] = result.Message;
//                }
//                else
//                {
//                    TempData["Error"] = result.Message;
//                }

//                return RedirectToAction(nameof(Edit), new { id = courseId });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting media {MediaId} from course {CourseId}", mediaId, courseId);
//                TempData["Error"] = "حدث خطأ غير متوقع أثناء حذف الوسائط";
//                return RedirectToAction(nameof(Edit), new { id = courseId });
//            }
//        }

//        // POST: Admin/Courses/Delete/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [Authorize(Policy = Policies.Course.Delete)]

//        public async Task<IActionResult> Delete(int id)
//        {
//            try
//            {
//                var result = await _courseService.DeleteCourseAsync(id);
//                if (result.IsSuccess)
//                {
//                    TempData["Success"] = "تم حذف الدورة بنجاح";
//                }
//                else
//                {
//                    TempData["Error"] = result.Message;
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error deleting course");
//                TempData["Error"] = "حدث خطأ أثناء حذف الدورة";
//            }
//            return RedirectToAction(nameof(Index));
//        }

//        private async Task<RequestResponse<string>> UploadAttachmentAsync(IFormFile file)
//        {
//            try
//            {
//                if (file == null || file.Length == 0)
//                {
//                    return RequestResponse<string>.BadRequest("الملف غير صالح");
//                }

//                // التحقق من حجم الملف
//                if (file.Length > 10 * 1024 * 1024) // 10MB
//                {
//                    return RequestResponse<string>.BadRequest("حجم الملف يجب أن يكون أقل من 10 ميجابايت");
//                }

//                // التحقق من نوع الملف (PDF فقط)
//                var allowedExtensions = new[] { ".pdf" };
//                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

//                if (!allowedExtensions.Contains(fileExtension))
//                {
//                    return RequestResponse<string>.BadRequest("نوع الملف غير مسموح. المسموح: PDF فقط");
//                }

//                // إنشاء اسم فريد للملف
//                var fileName = $"{Guid.NewGuid()}{fileExtension}";
//                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "courses");

//                // إنشاء المجلد إذا لم يكن موجوداً
//                if (!Directory.Exists(uploadsFolder))
//                {
//                    Directory.CreateDirectory(uploadsFolder);
//                }

//                var filePath = Path.Combine(uploadsFolder, fileName);

//                // حفظ الملف
//                using (var stream = new FileStream(filePath, FileMode.Create))
//                {
//                    await file.CopyToAsync(stream);
//                }

//                // إرجاع الـ URL
//                var fileUrl = $"/uploads/courses/{fileName}";
//                return RequestResponse<string>.Ok(fileUrl, "تم رفع الملف بنجاح");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error uploading attachment");
//                return RequestResponse<string>.InternalServerError("حدث خطأ أثناء رفع الملف");
//            }
//        }

//        private void DeleteAttachmentFile(string fileUrl)
//        {
//            try
//            {
//                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileUrl.TrimStart('/'));

//                if (System.IO.File.Exists(filePath))
//                {
//                    System.IO.File.Delete(filePath);
//                    _logger.LogInformation($"Deleted uploaded file: {filePath}");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Failed to delete uploaded file: {fileUrl}");
//            }
//        }

//        private async Task<RequestResponse<string>> UploadMediaFileAsync(IFormFile file)
//        {
//            try
//            {
//                if (file == null || file.Length == 0)
//                {
//                    return RequestResponse<string>.BadRequest("الملف غير صالح");
//                }

//                // التحقق من حجم الملف
//                if (file.Length > 10 * 1024 * 1024) // 10MB
//                {
//                    return RequestResponse<string>.BadRequest("حجم الصورة يجب أن يكون أقل من 10 ميجابايت");
//                }

//                // التحقق من نوع الملف
//                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
//                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

//                if (!allowedExtensions.Contains(fileExtension))
//                {
//                    return RequestResponse<string>.BadRequest("نوع الملف غير مسموح. المسموح: JPG, JPEG, PNG, GIF, BMP, WEBP");
//                }

//                // إنشاء اسم فريد للملف
//                var fileName = $"{Guid.NewGuid()}{fileExtension}";
//                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "course-media");

//                // إنشاء المجلد إذا لم يكن موجوداً
//                if (!Directory.Exists(uploadsFolder))
//                {
//                    Directory.CreateDirectory(uploadsFolder);
//                }

//                var filePath = Path.Combine(uploadsFolder, fileName);

//                // حفظ الملف
//                using (var stream = new FileStream(filePath, FileMode.Create))
//                {
//                    await file.CopyToAsync(stream);
//                }

//                // إرجاع الـ URL
//                var fileUrl = $"/uploads/course-media/{fileName}";
//                return RequestResponse<string>.Ok(fileUrl, "تم رفع الملف بنجاح");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error uploading media file");
//                return RequestResponse<string>.InternalServerError("حدث خطأ أثناء رفع الملف");
//            }
//        }

//        private async Task RollbackUploadedFilesAsync(List<string> filePaths)
//        {
//            if (!filePaths.Any()) return;

//            var deleteTasks = new List<Task>();

//            foreach (var filePath in filePaths.Distinct())
//            {
//                if (!string.IsNullOrEmpty(filePath))
//                {
//                    deleteTasks.Add(Task.Run(() => DeleteMediaFile(filePath)));
//                }
//            }

//            try
//            {
//                await Task.WhenAll(deleteTasks);
//                _logger.LogInformation("Successfully rolled back {Count} uploaded files", filePaths.Count);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error during file rollback for {Count} files", filePaths.Count);
//            }
//        }

//        private void DeleteMediaFile(string fileUrl)
//        {
//            try
//            {
//                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileUrl.TrimStart('/'));

//                if (System.IO.File.Exists(filePath))
//                {
//                    System.IO.File.Delete(filePath);
//                    _logger.LogInformation($"Deleted media file: {filePath}");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Failed to delete media file: {fileUrl}");
//            }
//        }
//    }
//}
using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace FClub.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<CoursesController> _logger;
        private readonly IMapper _mapper;
        private readonly IAppLocalizer _localizer;

        public CoursesController(
            IMapper mapper,
            ICourseService courseService,
            IWebHostEnvironment webHostEnvironment,
            ILogger<CoursesController> logger,
            IAppLocalizer localizer)
        {
            _mapper = mapper;
            _courseService = courseService;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
            _localizer = localizer;
        }

        // GET: Admin/Courses
        //[Authorize(Policy = Policies.Section.View)]
        public async Task<IActionResult> Index(int PageNumber = 1, int pageSize = 5, string? filter = null)
        {
            try
            {
                var result = await _courseService.GetAllCoursesForAdminAsync(PageNumber, pageSize, filter);
                return View(result ?? new FClub.Domain.DTOS.Filter.PagedResultN<CourseDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading paged courses for admin");
                TempData["Error"] = _localizer["ErrorLoadingCourses"];
                return View(new CourseListViewModel());
            }
        }

        // GET: Admin/Courses/Create
        //[Authorize(Policy = Policies.Course.Create)]
        public IActionResult Create()
        {
            var createDto = new CreateCourseDto();
            return View(createDto);
        }

        //// POST: Admin/Courses/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //[Authorize(Policy = Policies.Course.Create)]
        //public async Task<IActionResult> Create(CreateCourseDto createDto, IFormFile? attachmentFile)
        //{
        //    string? uploadedFilePath = null;

        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            // رفع الملف إن وُجد
        //            if (attachmentFile != null && attachmentFile.Length > 0)
        //            {
        //                var attachmentResult = await UploadAttachmentAsync(attachmentFile);
        //                if (attachmentResult.IsSuccess)
        //                {
        //                    createDto.AttachmentPath = attachmentResult.Data;
        //                    uploadedFilePath = attachmentResult.Data;
        //                }
        //                else
        //                {
        //                    TempData["Error"] = attachmentResult.Message;
        //                    ModelState.AddModelError("AttachmentFile", attachmentResult.Message);
        //                    return View(createDto);
        //                }
        //            }

        //            // محاولة إنشاء الدورة
        //            var result = await _courseService.CreateCourseAsync(createDto);

        //            if (result.IsSuccess)
        //            {
        //                TempData["Success"] = _localizer["CourseCreatedSuccessfully"];
        //                return RedirectToAction(nameof(Index));
        //            }

        //            // فشل الإنشاء → حذف الملف المرفوع
        //            if (!string.IsNullOrEmpty(uploadedFilePath))
        //            {
        //                DeleteAttachmentFile(uploadedFilePath);
        //            }

        //            TempData["Error"] = result.Message;

        //            // إضافة أخطاء الخدمة إلى ModelState
        //            foreach (var error in result.Errors)
        //            {
        //                ModelState.AddModelError("", error);
        //            }
        //        }

        //        return View(createDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        if (!string.IsNullOrEmpty(uploadedFilePath))
        //        {
        //            DeleteAttachmentFile(uploadedFilePath);
        //        }

        //        _logger.LogError(ex, "Error creating course");
        //        TempData["Error"] = _localizer["ErrorCreatingCourse"];
        //        ModelState.AddModelError("", _localizer["UnexpectedError"]);
        //        return View(createDto);
        //    }
        //}


            // POST: Admin/Courses/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            [Authorize(Policy = Policies.Course.Create)]
            public async Task<IActionResult> Create(CreateCourseDto createDto, IFormFile? attachmentFile, IFormFile? coverImage)
            {
                string? uploadedFilePath = null;
                string? uploadedCoverImagePath = null;

                try
                {
                    if (ModelState.IsValid)
                    {
                        // رفع صورة الغلاف إن وُجدت
                        if (coverImage != null && coverImage.Length > 0)
                        {
                            var coverImageResult = await UploadCoverImageAsync(coverImage);
                            if (coverImageResult.IsSuccess)
                            {
                                createDto.CoverImageUrl = coverImageResult.Data;
                                uploadedCoverImagePath = coverImageResult.Data;
                            }
                            else
                            {
                                TempData["Error"] = coverImageResult.Message;
                                ModelState.AddModelError("CoverImage", coverImageResult.Message);
                                return View(createDto);
                            }
                        }

                        // رفع الملف المرفق إن وُجد
                        if (attachmentFile != null && attachmentFile.Length > 0)
                        {
                            var attachmentResult = await UploadAttachmentAsync(attachmentFile);
                            if (attachmentResult.IsSuccess)
                            {
                                createDto.AttachmentPath = attachmentResult.Data;
                                uploadedFilePath = attachmentResult.Data;
                            }
                            else
                            {
                                // حذف صورة الغلاف إذا تم رفعها
                                if (!string.IsNullOrEmpty(uploadedCoverImagePath))
                                {
                                    DeleteCoverImageFile(uploadedCoverImagePath);
                                }

                                TempData["Error"] = attachmentResult.Message;
                                ModelState.AddModelError("AttachmentFile", attachmentResult.Message);
                                return View(createDto);
                            }
                        }

                        // محاولة إنشاء الدورة
                        var result = await _courseService.CreateCourseAsync(createDto);

                        if (result.IsSuccess)
                        {
                            TempData["Success"] = _localizer["CourseCreatedSuccessfully"];
                            return RedirectToAction(nameof(Index));
                        }

                        // فشل الإنشاء → حذف الملفات المرفوعة
                        if (!string.IsNullOrEmpty(uploadedFilePath))
                        {
                            DeleteAttachmentFile(uploadedFilePath);
                        }
                        if (!string.IsNullOrEmpty(uploadedCoverImagePath))
                        {
                            DeleteCoverImageFile(uploadedCoverImagePath);
                        }

                        TempData["Error"] = result.Message;

                        // إضافة أخطاء الخدمة إلى ModelState
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError("", error);
                        }
                    }

                    return View(createDto);
                }
                catch (Exception ex)
                {
                    // Rollback في حالة الخطأ
                    if (!string.IsNullOrEmpty(uploadedFilePath))
                    {
                        DeleteAttachmentFile(uploadedFilePath);
                    }
                    if (!string.IsNullOrEmpty(uploadedCoverImagePath))
                    {
                        DeleteCoverImageFile(uploadedCoverImagePath);
                    }

                    _logger.LogError(ex, "Error creating course");
                    TempData["Error"] = _localizer["ErrorCreatingCourse"];
                    ModelState.AddModelError("", _localizer["UnexpectedError"]);
                    return View(createDto);
                }
            }

        //    // GET: Admin/Courses/Edit/5
        //    [Authorize(Policy = Policies.Course.Edit)]
        //public async Task<IActionResult> Edit(int id)
        //{
        //    try
        //    {
        //        var courseDto = await _courseService.GetCourseByIdForAdminAsync(id);
        //        if (courseDto == null)
        //        {
        //            TempData["Error"] = _localizer["CourseNotFound"];
        //            return RedirectToAction(nameof(Index));
        //        }

        //        // الحصول على وسائط الدورة
        //        var mediaResult = await _courseService.GetCourseMediaAsync(id);
        //        if (mediaResult.IsSuccess)
        //        {
        //            ViewBag.CourseMedia = mediaResult.Data;
        //        }
        //        else
        //        {
        //            _logger.LogWarning("Failed to get course media for course {CourseId}: {Message}", id, mediaResult.Message);
        //            ViewBag.CourseMedia = new List<MediaDto>();
        //        }

        //        // التحويل اليدوي من CourseDto إلى UpdateCourseDto
        //        var updateDto = new UpdateCourseDto
        //        {

        //            StartDate = courseDto.StartDate,
        //            EndDate = courseDto.EndDate,

        //            AttachmentPath = courseDto.AttachmentPath,
        //            Translations = courseDto.Translations.Select(t => new UpdateCourseTranslationDto
        //            {
        //                LanguageCode = t.LanguageCode,
        //                Title = t.Title,
        //                Description = t.Description,
        //                Location = t.Location,
        //                Specialization = t.Specialization,
        //            }).ToList()
        //        };

        //        return View(updateDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error loading course for edit");
        //        TempData["Error"] = _localizer["ErrorLoadingCourse"];
        //        return RedirectToAction(nameof(Index));
        //    }
        //}
        // GET: Admin/Courses/Edit/5
        [Authorize(Policy = Policies.Course.Edit)]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var courseDto = await _courseService.GetCourseByIdForAdminAsync(id);
                if (courseDto == null)
                {
                    TempData["Error"] = _localizer["CourseNotFound"];
                    return RedirectToAction(nameof(Index));
                }

                // الحصول على وسائط الدورة
                var mediaResult = await _courseService.GetCourseMediaAsync(id);
                if (mediaResult.IsSuccess)
                {
                    ViewBag.CourseMedia = mediaResult.Data;
                }
                else
                {
                    _logger.LogWarning("Failed to get course media for course {CourseId}: {Message}", id, mediaResult.Message);
                    ViewBag.CourseMedia = new List<MediaDto>();
                }

                // التحويل اليدوي من CourseDto إلى UpdateCourseDto
                var updateDto = new UpdateCourseDto
                {
                    StartDate = courseDto.StartDate,
                    EndDate = courseDto.EndDate,
                    AttachmentPath = courseDto.AttachmentPath,
                    CoverImageUrl = courseDto.CoverImageUrl,
                    Translations = courseDto.Translations.Select(t => new UpdateCourseTranslationDto
                    {
                        LanguageCode = t.LanguageCode,
                        Title = t.Title,
                        Description = t.Description,
                        Location = t.Location,
                        Specialization = t.Specialization,
                    }).ToList()
                };

                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading course for edit");
                TempData["Error"] = _localizer["ErrorLoadingCourse"];
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task<RequestResponse<string>> UploadCoverImageAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return RequestResponse<string>.BadRequest(_localizer["InvalidFile"]);
                }

                // التحقق من حجم الملف (5MB للصور)
                if (file.Length > 5 * 1024 * 1024)
                {
                    return RequestResponse<string>.BadRequest(_localizer["CoverImageSizeExceeded"]);
                }

                // التحقق من نوع الملف (الصور فقط)
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return RequestResponse<string>.BadRequest(_localizer["InvalidCoverImageType"]);
                }

                // إنشاء اسم فريد للملف
                var fileName = $"cover_{Guid.NewGuid()}{fileExtension}";
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "course-covers");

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
                var fileUrl = $"/uploads/course-covers/{fileName}";
                return RequestResponse<string>.Ok(fileUrl, _localizer["CoverImageUploadedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading cover image");
                return RequestResponse<string>.InternalServerError(_localizer["CoverImageUploadError"]);
            }
        }
        private void DeleteCoverImageFile(string fileUrl)
        {
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileUrl.TrimStart('/'));

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    _logger.LogInformation($"Deleted cover image file: {filePath}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete cover image file: {fileUrl}");
            }
        }


        // POST: Admin/Courses/Edit/5
        //[HttpPost]
        //[Authorize(Policy = Policies.Course.Edit)]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, UpdateCourseDto updateDto, IFormFile? attachmentFile, List<IFormFile>? mediaFiles, bool removeAttachment = false)
        //{
        //    try
        //    {
        //        _logger.LogInformation("=== Edit Course POST Started ===");

        //        if (id <= 0)
        //        {
        //            return NotFound();
        //        }

        //        // إعادة تحميل بيانات الوسائط في حالة فشل النموذج
        //        var mediaResult = await _courseService.GetCourseMediaAsync(id);
        //        ViewBag.CourseMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

        //        if (!ModelState.IsValid)
        //        {
        //            _logger.LogWarning("ModelState is invalid");
        //            ViewData["Error"] = _localizer["InvalidFormData"];
        //            return View(updateDto);
        //        }

        //        // الحصول على البيانات الحالية
        //        var currentCourseResult = await _courseService.GetCourseByIdAsync(id);
        //        if (currentCourseResult == null)
        //        {
        //            ViewData["Error"] = _localizer["CourseNotFound"];
        //            return View(updateDto);
        //        }

        //        var currentCourse = currentCourseResult;
        //        updateDto.AttachmentPath = currentCourse.AttachmentPath;

        //        // Handle attachment upload/removal
        //        if (removeAttachment && !string.IsNullOrEmpty(currentCourse.AttachmentPath))
        //        {
        //            _logger.LogInformation("Removing existing attachment: {Path}", currentCourse.AttachmentPath);

        //            DeleteAttachmentFile(currentCourse.AttachmentPath);
        //            updateDto.AttachmentPath = null;

        //            ViewData["Success"] = _localizer["AttachmentDeletedSuccessfully"];

        //            // إذا كان هناك ملف جديد مرفوع، نرفعه
        //            if (attachmentFile != null && attachmentFile.Length > 0)
        //            {
        //                var attachmentResult = await UploadAttachmentAsync(attachmentFile);
        //                if (attachmentResult.IsSuccess)
        //                {
        //                    updateDto.AttachmentPath = attachmentResult.Data;
        //                    ViewData["Success"] = _localizer["AttachmentReplacedSuccessfully"];
        //                }
        //                else
        //                {
        //                    ViewData["Error"] = _localizer["AttachmentUploadFailed"];
        //                }
        //            }
        //        }
        //        else if (attachmentFile != null && attachmentFile.Length > 0)
        //        {
        //            var attachmentResult = await UploadAttachmentAsync(attachmentFile);
        //            if (attachmentResult.IsSuccess)
        //            {
        //                updateDto.AttachmentPath = attachmentResult.Data;

        //                // حذف الملف القديم إذا كان موجوداً
        //                if (!string.IsNullOrEmpty(currentCourse.AttachmentPath))
        //                {
        //                    DeleteAttachmentFile(currentCourse.AttachmentPath);
        //                }

        //                ViewData["Success"] = _localizer["AttachmentUpdatedSuccessfully"];
        //            }
        //            else
        //            {
        //                ViewData["Error"] = _localizer["AttachmentUploadFailed"];
        //            }
        //        }

        //        // Handle media files upload
        //        if (mediaFiles != null && mediaFiles.Any(f => f.Length > 0))
        //        {
        //            _logger.LogInformation("Processing {MediaFileCount} media files", mediaFiles.Count(f => f.Length > 0));

        //            // التحقق من الحد الأقصى للصور (4 صور)
        //            var currentMediaCount = ViewBag.CourseMedia != null ? ((List<MediaDto>)ViewBag.CourseMedia).Count : 0;
        //            var availableSlots = 4 - currentMediaCount;

        //            if (mediaFiles.Count(f => f.Length > 0) > availableSlots)
        //            {
        //                ViewData["Error"] = _localizer["MaxImagesExceeded"];
        //                return View(updateDto);
        //            }

        //            var mediaDtos = new List<CreateMediaDto>();
        //            var uploadedPaths = new List<string>();

        //            foreach (var file in mediaFiles.Where(f => f.Length > 0))
        //            {
        //                var uploadResult = await UploadMediaFileAsync(file);
        //                if (uploadResult.IsSuccess)
        //                {
        //                    uploadedPaths.Add(uploadResult.Data);
        //                    mediaDtos.Add(new CreateMediaDto
        //                    {
        //                        Url = uploadResult.Data,
        //                        Type = MediaType.Image,
        //                        Caption = Path.GetFileNameWithoutExtension(file.FileName),
        //                        DisplayOrder = 0
        //                    });
        //                }
        //                else
        //                {
        //                    // فشل رفع أحد الملفات → حذف جميع الملفات المرفوعة
        //                    await RollbackUploadedFilesAsync(uploadedPaths);
        //                    ViewData["Error"] = _localizer["MediaUploadFailed"];
        //                    return View(updateDto);
        //                }
        //            }

        //            if (mediaDtos.Any())
        //            {
        //                var addMediaResult = await _courseService.AddMultipleMediaToCourseAsync(id, mediaDtos);
        //                if (!addMediaResult.IsSuccess)
        //                {
        //                    await RollbackUploadedFilesAsync(uploadedPaths);
        //                    ViewData["Error"] = _localizer["MediaAddFailed"];
        //                    return View(updateDto);
        //                }

        //                _logger.LogInformation("Successfully added {Count} media files to course", mediaDtos.Count);
        //            }
        //        }

        //        _logger.LogInformation("Calling UpdateCourseAsync...");

        //        // تحديث الدورة
        //        var result = await _courseService.UpdateCourseAsync(id, updateDto);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = result.Message;
        //            return RedirectToAction(nameof(Index));
        //        }

        //        ViewData["Error"] = result.Message;
        //        return View(updateDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating course {Id}", id);
        //        ViewData["Error"] = _localizer["ErrorUpdatingCourse"];

        //        var mediaResult = await _courseService.GetCourseMediaAsync(id);
        //        ViewBag.CourseMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

        //        return View(updateDto);
        //    }
        //}

        // POST: Admin/Courses/Edit/5
        [HttpPost]
        [Authorize(Policy = Policies.Course.Edit)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateCourseDto updateDto, IFormFile? attachmentFile,
            IFormFile? coverImage, List<IFormFile>? mediaFiles, bool removeAttachment = false, bool removeCoverImage = false)
        {
            try
            {
                _logger.LogInformation("=== Edit Course POST Started ===");

                if (id <= 0)
                {
                    return NotFound();
                }

                // إعادة تحميل بيانات الوسائط في حالة فشل النموذج
                var mediaResult = await _courseService.GetCourseMediaAsync(id);
                ViewBag.CourseMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ModelState is invalid");
                    ViewData["Error"] = _localizer["InvalidFormData"];
                    return View(updateDto);
                }

                // الحصول على البيانات الحالية
                var currentCourseResult = await _courseService.GetCourseByIdAsync(id);
                if (currentCourseResult == null)
                {
                    ViewData["Error"] = _localizer["CourseNotFound"];
                    return View(updateDto);
                }

                var currentCourse = currentCourseResult;
                updateDto.AttachmentPath = currentCourse.AttachmentPath;
                updateDto.CoverImageUrl = currentCourse.CoverImageUrl;

                // Handle cover image upload/removal
                if (removeCoverImage && !string.IsNullOrEmpty(currentCourse.CoverImageUrl))
                {
                    _logger.LogInformation("Removing existing cover image: {Path}", currentCourse.CoverImageUrl);

                    DeleteCoverImageFile(currentCourse.CoverImageUrl);
                    updateDto.CoverImageUrl = null;

                    ViewData["Success"] = _localizer["CoverImageDeletedSuccessfully"];

                    // إذا كان هناك صورة جديدة مرفوعة، نرفعها
                    if (coverImage != null && coverImage.Length > 0)
                    {
                        var coverImageResult = await UploadCoverImageAsync(coverImage);
                        if (coverImageResult.IsSuccess)
                        {
                            updateDto.CoverImageUrl = coverImageResult.Data;
                            ViewData["Success"] = _localizer["CoverImageReplacedSuccessfully"];
                        }
                        else
                        {
                            ViewData["Error"] = _localizer["CoverImageUploadFailed"];
                        }
                    }
                }
                else if (coverImage != null && coverImage.Length > 0)
                {
                    var coverImageResult = await UploadCoverImageAsync(coverImage);
                    if (coverImageResult.IsSuccess)
                    {
                        updateDto.CoverImageUrl = coverImageResult.Data;

                        // حذف الصورة القديمة إذا كانت موجودة
                        if (!string.IsNullOrEmpty(currentCourse.CoverImageUrl))
                        {
                            DeleteCoverImageFile(currentCourse.CoverImageUrl);
                        }

                        ViewData["Success"] = _localizer["CoverImageUpdatedSuccessfully"];
                    }
                    else
                    {
                        ViewData["Error"] = _localizer["CoverImageUploadFailed"];
                    }
                }

                // Handle attachment upload/removal
                if (removeAttachment && !string.IsNullOrEmpty(currentCourse.AttachmentPath))
                {
                    _logger.LogInformation("Removing existing attachment: {Path}", currentCourse.AttachmentPath);

                    DeleteAttachmentFile(currentCourse.AttachmentPath);
                    updateDto.AttachmentPath = null;

                    ViewData["Success"] = _localizer["AttachmentDeletedSuccessfully"];

                    // إذا كان هناك ملف جديد مرفوع، نرفعه
                    if (attachmentFile != null && attachmentFile.Length > 0)
                    {
                        var attachmentResult = await UploadAttachmentAsync(attachmentFile);
                        if (attachmentResult.IsSuccess)
                        {
                            updateDto.AttachmentPath = attachmentResult.Data;
                            ViewData["Success"] = _localizer["AttachmentReplacedSuccessfully"];
                        }
                        else
                        {
                            ViewData["Error"] = _localizer["AttachmentUploadFailed"];
                        }
                    }
                }
                else if (attachmentFile != null && attachmentFile.Length > 0)
                {
                    var attachmentResult = await UploadAttachmentAsync(attachmentFile);
                    if (attachmentResult.IsSuccess)
                    {
                        updateDto.AttachmentPath = attachmentResult.Data;

                        // حذف الملف القديم إذا كان موجوداً
                        if (!string.IsNullOrEmpty(currentCourse.AttachmentPath))
                        {
                            DeleteAttachmentFile(currentCourse.AttachmentPath);
                        }

                        ViewData["Success"] = _localizer["AttachmentUpdatedSuccessfully"];
                    }
                    else
                    {
                        ViewData["Error"] = _localizer["AttachmentUploadFailed"];
                    }
                }

                // Handle media files upload
                if (mediaFiles != null && mediaFiles.Any(f => f.Length > 0))
                {
                    _logger.LogInformation("Processing {MediaFileCount} media files", mediaFiles.Count(f => f.Length > 0));

                    // التحقق من الحد الأقصى للصور (4 صور)
                    var currentMediaCount = ViewBag.CourseMedia != null ? ((List<MediaDto>)ViewBag.CourseMedia).Count : 0;
                    var availableSlots = 4 - currentMediaCount;

                    if (mediaFiles.Count(f => f.Length > 0) > availableSlots)
                    {
                        ViewData["Error"] = _localizer["MaxImagesExceeded"];
                        return View(updateDto);
                    }

                    var mediaDtos = new List<CreateMediaDto>();
                    var uploadedPaths = new List<string>();

                    foreach (var file in mediaFiles.Where(f => f.Length > 0))
                    {
                        var uploadResult = await UploadMediaFileAsync(file);
                        if (uploadResult.IsSuccess)
                        {
                            uploadedPaths.Add(uploadResult.Data);
                            mediaDtos.Add(new CreateMediaDto
                            {
                                Url = uploadResult.Data,
                                Type = MediaType.Image,
                                Caption = Path.GetFileNameWithoutExtension(file.FileName),
                                DisplayOrder = 0
                            });
                        }
                        else
                        {
                            // فشل رفع أحد الملفات → حذف جميع الملفات المرفوعة
                            await RollbackUploadedFilesAsync(uploadedPaths);
                            ViewData["Error"] = _localizer["MediaUploadFailed"];
                            return View(updateDto);
                        }
                    }

                    if (mediaDtos.Any())
                    {
                        var addMediaResult = await _courseService.AddMultipleMediaToCourseAsync(id, mediaDtos);
                        if (!addMediaResult.IsSuccess)
                        {
                            await RollbackUploadedFilesAsync(uploadedPaths);
                            ViewData["Error"] = _localizer["MediaAddFailed"];
                            return View(updateDto);
                        }

                        _logger.LogInformation("Successfully added {Count} media files to course", mediaDtos.Count);
                    }
                }

                _logger.LogInformation("Calling UpdateCourseAsync...");

                // تحديث الدورة
                var result = await _courseService.UpdateCourseAsync(id, updateDto);

                if (result.IsSuccess)
                {
                    TempData["Success"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }

                ViewData["Error"] = result.Message;
                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course {Id}", id);
                ViewData["Error"] = _localizer["ErrorUpdatingCourse"];

                var mediaResult = await _courseService.GetCourseMediaAsync(id);
                ViewBag.CourseMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

                return View(updateDto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Course.Edit)]
        public async Task<IActionResult> AddMediaToCourse(int courseId, List<IFormFile> mediaFiles)
        {
            try
            {
                _logger.LogInformation("=== AddMediaToCourse Started ===");
                _logger.LogInformation("CourseId: {CourseId}", courseId);
                _logger.LogInformation("MediaFiles Count: {Count}", mediaFiles?.Count ?? 0);

                if (courseId <= 0)
                {
                    _logger.LogWarning("Invalid course ID: {CourseId}", courseId);
                    TempData["Error"] = _localizer["InvalidCourseId"];
                    return RedirectToAction(nameof(Edit), new { id = courseId });
                }

                if (mediaFiles == null)
                {
                    _logger.LogWarning("mediaFiles is NULL");
                    TempData["Error"] = _localizer["NoFilesReceived"];
                    return RedirectToAction(nameof(Edit), new { id = courseId });
                }

                if (!mediaFiles.Any())
                {
                    _logger.LogWarning("mediaFiles is empty");
                    TempData["Error"] = _localizer["NoImagesSelected"];
                    return RedirectToAction(nameof(Edit), new { id = courseId });
                }

                _logger.LogInformation("Processing {FileCount} files", mediaFiles.Count);

                var mediaDtos = new List<CreateMediaDto>();
                var uploadedPaths = new List<string>();

                // رفع الملفات
                foreach (var file in mediaFiles)
                {
                    _logger.LogInformation("Processing file: {FileName}, Size: {Size}",
                        file.FileName, file.Length);

                    if (file != null && file.Length > 0)
                    {
                        var uploadResult = await UploadMediaFileAsync(file);
                        if (uploadResult.IsSuccess)
                        {
                            _logger.LogInformation("File uploaded successfully: {Url}", uploadResult.Data);
                            uploadedPaths.Add(uploadResult.Data);
                            mediaDtos.Add(new CreateMediaDto
                            {
                                Url = uploadResult.Data,
                                Type = MediaType.Image,
                                Caption = Path.GetFileNameWithoutExtension(file.FileName),
                                DisplayOrder = 0
                            });
                        }
                        else
                        {
                            _logger.LogError("File upload failed: {Message}", uploadResult.Message);
                            await RollbackUploadedFilesAsync(uploadedPaths);
                            TempData["Error"] = uploadResult.Message;
                            return RedirectToAction(nameof(Edit), new { id = courseId });
                        }
                    }
                }

                _logger.LogInformation("Calling AddMultipleMediaToCourseAsync with {Count} media items", mediaDtos.Count);

                // إضافة الوسائط إلى قاعدة البيانات
                var result = await _courseService.AddMultipleMediaToCourseAsync(courseId, mediaDtos);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Media added successfully: {Message}", result.Message);
                    TempData["Success"] = result.Message;
                }
                else
                {
                    _logger.LogError("Failed to add media: {Message}", result.Message);
                    await RollbackUploadedFilesAsync(uploadedPaths);
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction(nameof(Edit), new { id = courseId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding media to course {CourseId}", courseId);
                TempData["Error"] = _localizer["ErrorAddingMedia"];
                return RedirectToAction(nameof(Edit), new { id = courseId });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Course.Delete)]
        public async Task<IActionResult> DeleteMediaFromCourse(int courseId, int mediaId)
        {
            try
            {
                _logger.LogDebug("Deleting media {MediaId} from course {CourseId}", mediaId, courseId);

                if (courseId <= 0 || mediaId <= 0)
                {
                    TempData["Error"] = _localizer["InvalidId"];
                    return RedirectToAction(nameof(Edit), new { id = courseId });
                }

                var result = await _courseService.DeleteMediaFromCourseAsync(mediaId);

                if (result.IsSuccess)
                {
                    TempData["Success"] = result.Message;
                }
                else
                {
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction(nameof(Edit), new { id = courseId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting media {MediaId} from course {CourseId}", mediaId, courseId);
                TempData["Error"] = _localizer["ErrorDeletingMedia"];
                return RedirectToAction(nameof(Edit), new { id = courseId });
            }
        }

        // POST: Admin/Courses/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Course.Delete)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _courseService.DeleteCourseAsync(id);
                if (result.IsSuccess)
                {
                    TempData["Success"] = _localizer["CourseDeletedSuccessfully"];
                }
                else
                {
                    TempData["Error"] = result.Message;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course");
                TempData["Error"] = _localizer["ErrorDeletingCourse"];
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<RequestResponse<string>> UploadAttachmentAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return RequestResponse<string>.BadRequest(_localizer["InvalidFile"]);
                }

                // التحقق من حجم الملف
                if (file.Length > 10 * 1024 * 1024) // 10MB
                {
                    return RequestResponse<string>.BadRequest(_localizer["FileSizeExceeded"]);
                }

                // التحقق من نوع الملف (PDF فقط)
                var allowedExtensions = new[] { ".pdf" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return RequestResponse<string>.BadRequest(_localizer["InvalidFileType"]);
                }

                // إنشاء اسم فريد للملف
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "courses");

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
                var fileUrl = $"/uploads/courses/{fileName}";
                return RequestResponse<string>.Ok(fileUrl, _localizer["FileUploadedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading attachment");
                return RequestResponse<string>.InternalServerError(_localizer["FileUploadError"]);
            }
        }

        private void DeleteAttachmentFile(string fileUrl)
        {
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileUrl.TrimStart('/'));

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    _logger.LogInformation($"Deleted uploaded file: {filePath}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete uploaded file: {fileUrl}");
            }
        }

        private async Task<RequestResponse<string>> UploadMediaFileAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return RequestResponse<string>.BadRequest(_localizer["InvalidFile"]);
                }

                // التحقق من حجم الملف
                if (file.Length > 10 * 1024 * 1024) // 10MB
                {
                    return RequestResponse<string>.BadRequest(_localizer["ImageSizeExceeded"]);
                }

                // التحقق من نوع الملف
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return RequestResponse<string>.BadRequest(_localizer["InvalidImageType"]);
                }

                // إنشاء اسم فريد للملف
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "course-media");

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
                var fileUrl = $"/uploads/course-media/{fileName}";
                return RequestResponse<string>.Ok(fileUrl, _localizer["FileUploadedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading media file");
                return RequestResponse<string>.InternalServerError(_localizer["FileUploadError"]);
            }
        }

        private async Task RollbackUploadedFilesAsync(List<string> filePaths)
        {
            if (!filePaths.Any()) return;

            var deleteTasks = new List<Task>();

            foreach (var filePath in filePaths.Distinct())
            {
                if (!string.IsNullOrEmpty(filePath))
                {
                    deleteTasks.Add(Task.Run(() => DeleteMediaFile(filePath)));
                }
            }

            try
            {
                await Task.WhenAll(deleteTasks);
                _logger.LogInformation("Successfully rolled back {Count} uploaded files", filePaths.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during file rollback for {Count} files", filePaths.Count);
            }
        }

        private void DeleteMediaFile(string fileUrl)
        {
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileUrl.TrimStart('/'));

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    _logger.LogInformation($"Deleted media file: {filePath}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete media file: {fileUrl}");
            }
        }
    }
}