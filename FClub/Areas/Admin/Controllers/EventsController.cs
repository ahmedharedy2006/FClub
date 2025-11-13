using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Areas.Admin.VM;
using FClub.Domain.DTOS.Event;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FClub.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EventsController : Controller
    {
        private readonly IEventService _eventService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<EventsController> _logger;
        private readonly IMapper _mapper;

        public EventsController(
            IMapper mapper,
            IEventService eventService,
            IWebHostEnvironment webHostEnvironment,
            ILogger<EventsController> logger)
        {
            _mapper = mapper;
            _eventService = eventService;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        // GET: Admin/Events
        [Authorize(Policy = Policies.Event.View)]

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string? filter = null)
        {
            try
            {
                var result = await _eventService.GetAllEventsForAdminAsync(page, pageSize, filter);



                return View(result ?? new PagedResult<EventDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading events for admin");
                TempData["Error"] = "حدث خطأ أثناء تحميل الفعاليات";
                return View(new PagedResult<EventDto>());
            }
        }


        // GET: Admin/Events/Create
        [Authorize(Policy = Policies.Event.Create)]

        public IActionResult Create()
        {
            var createDto = new CreateEventDto();
            return View(createDto);
        }

        //// POST: Admin/Events/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(CreateEventDto createDto, IFormFile? attachmentFile)
        //{
        //    try
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            // Handle attachment upload
        //            if (attachmentFile != null && attachmentFile.Length > 0)
        //            {
        //                var attachmentResult = await UploadAttachmentAsync(attachmentFile);
        //                if (attachmentResult.IsSuccess)
        //                {
        //                    createDto.AttachmentFile = attachmentResult.Data;
        //                }
        //                else
        //                {
        //                    TempData["Error"] = attachmentResult.Message;
        //                    return View(createDto);
        //                }
        //            }

        //            var result = await _eventService.CreateEventAsync(createDto);

        //            if (result.IsSuccess)
        //            {
        //                TempData["Success"] = "تم إنشاء الفعالية بنجاح";
        //                return RedirectToAction(nameof(Index));
        //            }

        //            TempData["Error"] = result.Message;
        //            ModelState.AddModelError("", result.Message);
        //        }

        //        return View(createDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error creating event");
        //        TempData["Error"] = "حدث خطأ أثناء إنشاء الفعالية";
        //        return View(createDto);
        //    }
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(CreateEventDto createDto, IFormFile? attachmentFile)
        //{
        //    string? uploadedFilePath = null; // مسار الملف المرفوع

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
        //                    uploadedFilePath = attachmentResult.Data; // حفظ المسار لحذفه لاحقًا عند الحاجة
        //                }
        //                else
        //                {
        //                    TempData["Error"] = attachmentResult.Message;
        //                    return View(createDto);
        //                }
        //            }

        //            // محاولة إنشاء الفعالية
        //            var result = await _eventService.CreateEventAsync(createDto);

        //            if (result.IsSuccess)
        //            {
        //                TempData["Success"] = "تم إنشاء الفعالية بنجاح";
        //                return RedirectToAction(nameof(Index));
        //            }

        //            // فشل الإنشاء → حذف الملف المرفوع (إن وجد)
        //            if (!string.IsNullOrEmpty(uploadedFilePath))
        //            {
        //                DeleteAttachmentFile(uploadedFilePath);
        //            }

        //            TempData["Error"] = result.Message;
        //            ModelState.AddModelError("", result.Message);
        //        }

        //        return View(createDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        // في حالة حدوث خطأ مفاجئ → حذف الملف إن وُجد
        //        if (!string.IsNullOrEmpty(uploadedFilePath))
        //        {
        //            DeleteAttachmentFile(uploadedFilePath);
        //        }

        //        _logger.LogError(ex, "Error creating event");
        //        TempData["Error"] = "حدث خطأ أثناء إنشاء الفعالية";
        //        return View(createDto);
        //    }
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Event.Create)]

        public async Task<IActionResult> Create(CreateEventDto createDto, IFormFile? attachmentFile)
        {
            string? uploadedFilePath = null;

            try
            {
                if (ModelState.IsValid)
                {
                    // رفع الملف إن وُجد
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
                            TempData["Error"] = attachmentResult.Message;
                            // حفظ حالة النموذج في ModelState
                            ModelState.AddModelError("AttachmentFile", attachmentResult.Message);
                            return View(createDto);
                        }
                    }

                    // محاولة إنشاء الفعالية
                    var result = await _eventService.CreateEventAsync(createDto);

                    if (result.IsSuccess)
                    {
                        TempData["Success"] = "تم إنشاء الفعالية بنجاح";
                        return RedirectToAction(nameof(Index));
                    }

                    // فشل الإنشاء → حذف الملف المرفوع
                    if (!string.IsNullOrEmpty(uploadedFilePath))
                    {
                        DeleteAttachmentFile(uploadedFilePath);
                    }

                    TempData["Error"] = result.Message;

                    // إضافة أخطاء الخدمة إلى ModelState
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }

                // في حالة وجود أخطاء في ModelState، ستعود البيانات تلقائياً
                return View(createDto);
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(uploadedFilePath))
                {
                    DeleteAttachmentFile(uploadedFilePath);
                }

                _logger.LogError(ex, "Error creating event");
                TempData["Error"] = "حدث خطأ أثناء إنشاء الفعالية";

                // إضافة خطأ الاستثناء إلى ModelState
                ModelState.AddModelError("", "حدث خطأ غير متوقع. الرجاء المحاولة مرة أخرى.");
                return View(createDto);
            }
        }
        // GET: Admin/Events/Edit/5
        [Authorize(Policy = Policies.Event.Edit)]

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var eventDto = await _eventService.GetEventByIdForAdminAsync(id);
                if (eventDto == null)
                {
                    TempData["Error"] = "الفعالية غير موجودة";
                    return RedirectToAction(nameof(Index));
                }

                // الحصول على وسائط الفعالية باستخدام الـ Service الجديد
                var mediaResult = await _eventService.GetEventMediaAsync(id);
                if (mediaResult.IsSuccess)
                {
                    ViewBag.EventMedia = mediaResult.Data;
                }
                else
                {
                    _logger.LogWarning("Failed to get event media for event {EventId}: {Message}", id, mediaResult.Message);
                    ViewBag.EventMedia = new List<MediaDto>();
                }

                // التحويل اليدوي من EventDto إلى UpdateEventDto
                var updateDto = new UpdateEventDto
                {
                    EventType = eventDto.EventType,

                    StartDate = eventDto.StartDate,
                    EndDate=eventDto.Enddate,
                    MediaCount=mediaResult.Data?.Count??0,
                    AttachmentPath = eventDto.AttachmentPath,
                    Translations = eventDto.Translations.Select(t => new UpdateEventTranslationDto
                    {
                        Id = t.Id,
                        LanguageCode = t.LanguageCode,
                        Title = t.Title,
                        Description = t.Description,
                        Location = t.Location,
                        AgeGroup = t.AgeGroup,
                    }).ToList()
                };

                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading event for edit");
                TempData["Error"] = "حدث خطأ أثناء تحميل الفعالية";
                return RedirectToAction(nameof(Index));
            }
        }
        //// POST: Admin/Events/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, UpdateEventDto updateDto, IFormFile? attachmentFile, bool removeAttachment = false)
        //{
        //    try
        //    {
        //        _logger.LogInformation("=== Edit POST Started ===");
        //        _logger.LogInformation("Event ID: {Id}", id);

        //        if (id <= 0)
        //        {
        //            _logger.LogWarning("Invalid event ID: {Id}", id);
        //            return NotFound();
        //        }

        //        // إعادة تحميل بيانات الوسائط في حالة فشل النموذج
        //        var mediaResult = await _eventService.GetEventMediaAsync(id);
        //        if (mediaResult.IsSuccess)
        //        {
        //            ViewBag.EventMedia = mediaResult.Data;
        //        }
        //        else
        //        {
        //            ViewBag.EventMedia = new List<MediaDto>();
        //        }

        //        if (!ModelState.IsValid)
        //        {
        //            _logger.LogWarning("ModelState is invalid");
        //            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
        //            {
        //                _logger.LogWarning("Model error: {Error}", error.ErrorMessage);
        //            }

        //            TempData["Error"] = "بيانات النموذج غير صالحة";
        //            return View(updateDto);
        //        }

        //        _logger.LogInformation("ModelState is valid, processing update...");

        //        // الحصول على البيانات الحالية أولاً للحفاظ على المرفق
        //        var currentEventResult = await _eventService.GetEventByIdAsync(id);
        //        if (currentEventResult == null )
        //        {
        //            _logger.LogWarning("Current event not found: {Id}", id);
        //            TempData["Error"] = "الفعالية غير موجودة";
        //            return View(updateDto);
        //        }

        //        var currentEvent = currentEventResult;

        //        // الحفاظ على رابط المرفق الحالي افتراضياً
        //        updateDto.AttachmentPath = currentEvent.AttachmentPath;
        //        _logger.LogInformation("Current attachment path: {Path}", updateDto.AttachmentPath);

        //        // Handle attachment upload/removal
        //        if (attachmentFile != null && attachmentFile.Length > 0)
        //        {
        //            _logger.LogInformation("New attachment file provided: {FileName}, Size: {Size}",
        //                attachmentFile.FileName, attachmentFile.Length);

        //            // Upload new attachment
        //            var attachmentResult = await UploadAttachmentAsync(attachmentFile);
        //            if (attachmentResult.IsSuccess)
        //            {
        //                _logger.LogInformation("Attachment uploaded successfully: {Url}", attachmentResult.Data);
        //                updateDto.AttachmentPath = attachmentResult.Data;

        //                // حذف الملف القديم إذا كان موجوداً
        //                if (!string.IsNullOrEmpty(currentEvent.AttachmentPath))
        //                {
        //                    DeleteAttachmentFile(currentEvent.AttachmentPath);
        //                    _logger.LogInformation("Old attachment deleted: {Path}", currentEvent.AttachmentPath);
        //                }
        //            }
        //            else
        //            {
        //                _logger.LogWarning("Attachment upload failed: {Message}", attachmentResult.Message);
        //                TempData["Error"] = $"فشل رفع الملف المرفق: {attachmentResult.Message}";
        //                // نستمر في العملية بدون تحديث المرفق
        //            }
        //        }
        //        else if (removeAttachment && !string.IsNullOrEmpty(currentEvent.AttachmentPath))
        //        {
        //            _logger.LogInformation("Removing existing attachment: {Path}", currentEvent.AttachmentPath);
        //            // Remove existing attachment
        //            DeleteAttachmentFile(currentEvent.AttachmentPath);
        //            updateDto.AttachmentPath = null;
        //        }

        //        _logger.LogInformation("Calling UpdateEventAsync...");

        //        // تحديث الفعالية
        //        var result = await _eventService.UpdateEventAsync(id, updateDto);

        //        if (result.IsSuccess)
        //        {
        //            _logger.LogInformation("Event updated successfully: {Message}", result.Message);
        //            TempData["Success"] = result.Message;
        //            return RedirectToAction(nameof(Index));
        //        }

        //        _logger.LogError("Failed to update event: {Message}", result.Message);
        //        TempData["Error"] = result.Message;
        //        ModelState.AddModelError("", result.Message);

        //        return View(updateDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating event {Id}", id);
        //        TempData["Error"] = "حدث خطأ غير متوقع أثناء تحديث الفعالية";

        //        // إعادة تحميل بيانات الوسائط في حالة الخطأ
        //        var mediaResult = await _eventService.GetEventMediaAsync(id);
        //        ViewBag.EventMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

        //        return View(updateDto);
        //    }
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Event.Edit)]

        public async Task<IActionResult> Edit(int id, UpdateEventDto updateDto, IFormFile? attachmentFile, List<IFormFile>? mediaFiles, bool removeAttachment = false)
        {
            try
            {
                _logger.LogInformation("=== Edit POST Started ===");

                if (id <= 0)
                {
                    return NotFound();
                }

                // إعادة تحميل بيانات الوسائط في حالة فشل النموذج
                var mediaResult = await _eventService.GetEventMediaAsync(id);
                ViewBag.EventMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("ModelState is invalid");
                    ViewData["Error"] = "بيانات النموذج غير صالحة"; // 🔥 استخدام ViewData بدلاً من TempData
                    return View(updateDto);
                }

                // الحصول على البيانات الحالية
                var currentEventResult = await _eventService.GetEventByIdAsync(id);
                if (currentEventResult == null)
                {
                    ViewData["Error"] = "الفعالية غير موجودة"; // 🔥 استخدام ViewData
                    return View(updateDto);
                }

                var currentEvent = currentEventResult;
                updateDto.AttachmentPath = currentEvent.AttachmentPath;

                // Handle attachment upload/removal
                if (removeAttachment && !string.IsNullOrEmpty(currentEvent.AttachmentPath))
                {
                    _logger.LogInformation("Removing existing attachment: {Path}", currentEvent.AttachmentPath);

                    // Remove existing attachment
                    DeleteAttachmentFile(currentEvent.AttachmentPath);
                    updateDto.AttachmentPath = null;

                    // 🔥 إضافة رسالة نجاح
                    ViewData["Success"] = "تم حذف المرفق بنجاح";

                    // إذا كان هناك ملف جديد مرفوع، نرفعه
                    if (attachmentFile != null && attachmentFile.Length > 0)
                    {
                        var attachmentResult = await UploadAttachmentAsync(attachmentFile);
                        if (attachmentResult.IsSuccess)
                        {
                            updateDto.AttachmentPath = attachmentResult.Data;
                            ViewData["Success"] = "تم استبدال المرفق بنجاح"; // 🔥 تحديث الرسالة
                        }
                        else
                        {
                            ViewData["Error"] = $"فشل رفع الملف المرفق الجديد: {attachmentResult.Message}";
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
                        if (!string.IsNullOrEmpty(currentEvent.AttachmentPath))
                        {
                            DeleteAttachmentFile(currentEvent.AttachmentPath);
                        }

                        ViewData["Success"] = "تم تحديث المرفق بنجاح"; // 🔥 إضافة رسالة نجاح
                    }
                    else
                    {
                        ViewData["Error"] = $"فشل رفع الملف المرفق: {attachmentResult.Message}";
                    }
                }
                //Handle media files upload
                if (mediaFiles != null && mediaFiles.Any(f => f.Length > 0))
                {
                    _logger.LogInformation("Processing {MediaFileCount} media files", mediaFiles.Count(f => f.Length > 0));

                    // التحقق من الحد الأقصى للصور (4 صور)
                    var currentMediaCount = ViewBag.EventMedia != null ? ((List<MediaDto>)ViewBag.EventMedia).Count : 0;
                    var availableSlots = 4 - currentMediaCount;

                    if (mediaFiles.Count(f => f.Length > 0) > availableSlots)
                    {
                        TempData["Error"] = $"لا يمكن إضافة أكثر من {availableSlots} صورة. الحد الأقصى المسموح هو 4 صور للفعالية.";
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
                            TempData["Error"] = $"فشل رفع الصور: {uploadResult.Message}";
                            return View(updateDto);
                        }
                    }

                    if (mediaDtos.Any())
                    {
                        var addMediaResult = await _eventService.AddMultipleMediaToEventAsync(id, mediaDtos);
                        if (!addMediaResult.IsSuccess)
                        {
                            await RollbackUploadedFilesAsync(uploadedPaths);
                            TempData["Error"] = $"فشل في إضافة الصور: {addMediaResult.Message}";
                            return View(updateDto);
                        }

                        _logger.LogInformation("Successfully added {Count} media files to event", mediaDtos.Count);
                    }
                }

                _logger.LogInformation("Calling UpdateEventAsync...");

                // تحديث الفعالية
                var result = await _eventService.UpdateEventAsync(id, updateDto);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Event updated successfully: {Message}", result.Message);
                    TempData["Success"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogError("Failed to update event: {Message}", result.Message);
                TempData["Error"] = result.Message;
                ModelState.AddModelError("", result.Message);

                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating event {Id}", id);
                TempData["Error"] = "حدث خطأ غير متوقع أثناء تحديث الفعالية";

                // إعادة تحميل بيانات الوسائط في حالة الخطأ
                var mediaResult = await _eventService.GetEventMediaAsync(id);
                ViewBag.EventMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

                return View(updateDto);
            }

        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, UpdateEventDto updateDto, IFormFile? attachmentFile, List<IFormFile>? mediaFiles, bool removeAttachment = false)
        //{
        //    try
        //    {
        //        _logger.LogInformation("=== Edit POST Started ===");
        //        _logger.LogInformation("Event ID: {Id}", id);

        //        if (id <= 0)
        //        {
        //            _logger.LogWarning("Invalid event ID: {Id}", id);
        //            return NotFound();
        //        }

        //        // إعادة تحميل بيانات الوسائط في حالة فشل النموذج
        //        var mediaResult = await _eventService.GetEventMediaAsync(id);
        //        if (mediaResult.IsSuccess)
        //        {
        //            ViewBag.EventMedia = mediaResult.Data;
        //        }
        //        else
        //        {
        //            ViewBag.EventMedia = new List<MediaDto>();
        //        }

        //        if (!ModelState.IsValid)
        //        {
        //            _logger.LogWarning("ModelState is invalid");
        //            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
        //            {
        //                _logger.LogWarning("Model error: {Error}", error.ErrorMessage);
        //            }

        //            TempData["Error"] = "بيانات النموذج غير صالحة";
        //            return View(updateDto);
        //        }

        //        _logger.LogInformation("ModelState is valid, processing update...");

        //        // الحصول على البيانات الحالية أولاً للحفاظ على المرفق
        //        var currentEventResult = await _eventService.GetEventByIdAsync(id);
        //        if (currentEventResult == null)
        //        {
        //            _logger.LogWarning("Current event not found: {Id}", id);
        //            TempData["Error"] = "الفعالية غير موجودة";
        //            return View(updateDto);
        //        }

        //        var currentEvent = currentEventResult;

        //        // الحفاظ على رابط المرفق الحالي افتراضياً
        //        updateDto.AttachmentPath = currentEvent.AttachmentPath;
        //        _logger.LogInformation("Current attachment path: {Path}", updateDto.AttachmentPath);

        //        // Handle attachment upload/removal - التحديث
        //        if (removeAttachment && !string.IsNullOrEmpty(currentEvent.AttachmentPath))
        //        {
        //            _logger.LogInformation("Removing existing attachment: {Path}", currentEvent.AttachmentPath);
        //            // Remove existing attachment
        //            DeleteAttachmentFile(currentEvent.AttachmentPath);
        //            updateDto.AttachmentPath = null;

        //            // إذا كان هناك ملف جديد مرفوع، نرفعه
        //            if (attachmentFile != null && attachmentFile.Length > 0)
        //            {
        //                _logger.LogInformation("New attachment file provided after removal: {FileName}, Size: {Size}",
        //                    attachmentFile.FileName, attachmentFile.Length);

        //                var attachmentResult = await UploadAttachmentAsync(attachmentFile);
        //                if (attachmentResult.IsSuccess)
        //                {
        //                    _logger.LogInformation("New attachment uploaded successfully: {Url}", attachmentResult.Data);
        //                    updateDto.AttachmentPath = attachmentResult.Data;
        //                }
        //                else
        //                {
        //                    _logger.LogWarning("New attachment upload failed: {Message}", attachmentResult.Message);
        //                    TempData["Error"] = $"فشل رفع الملف المرفق الجديد: {attachmentResult.Message}";
        //                }
        //            }
        //        }
        //        else if (attachmentFile != null && attachmentFile.Length > 0)
        //        {
        //            _logger.LogInformation("New attachment file provided: {FileName}, Size: {Size}",
        //                attachmentFile.FileName, attachmentFile.Length);

        //            // Upload new attachment
        //            var attachmentResult = await UploadAttachmentAsync(attachmentFile);
        //            if (attachmentResult.IsSuccess)
        //            {
        //                _logger.LogInformation("Attachment uploaded successfully: {Url}", attachmentResult.Data);
        //                updateDto.AttachmentPath = attachmentResult.Data;

        //                // حذف الملف القديم إذا كان موجوداً
        //                if (!string.IsNullOrEmpty(currentEvent.AttachmentPath))
        //                {
        //                    DeleteAttachmentFile(currentEvent.AttachmentPath);
        //                    _logger.LogInformation("Old attachment deleted: {Path}", currentEvent.AttachmentPath);
        //                }
        //            }
        //            else
        //            {
        //                _logger.LogWarning("Attachment upload failed: {Message}", attachmentResult.Message);
        //                TempData["Error"] = $"فشل رفع الملف المرفق: {attachmentResult.Message}";
        //                // نستمر في العملية بدون تحديث المرفق
        //            }
        //        }

        //        // Handle media files upload
        //        if (mediaFiles != null && mediaFiles.Any(f => f.Length > 0))
        //        {
        //            _logger.LogInformation("Processing {MediaFileCount} media files", mediaFiles.Count(f => f.Length > 0));

        //            // التحقق من الحد الأقصى للصور (4 صور)
        //            var currentMediaCount = ViewBag.EventMedia != null ? ((List<MediaDto>)ViewBag.EventMedia).Count : 0;
        //            var availableSlots = 4 - currentMediaCount;

        //            if (mediaFiles.Count(f => f.Length > 0) > availableSlots)
        //            {
        //                TempData["Error"] = $"لا يمكن إضافة أكثر من {availableSlots} صورة. الحد الأقصى المسموح هو 4 صور للفعالية.";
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
        //                    TempData["Error"] = $"فشل رفع الصور: {uploadResult.Message}";
        //                    return View(updateDto);
        //                }
        //            }

        //            if (mediaDtos.Any())
        //            {
        //                var addMediaResult = await _eventService.AddMultipleMediaToEventAsync(id, mediaDtos);
        //                if (!addMediaResult.IsSuccess)
        //                {
        //                    await RollbackUploadedFilesAsync(uploadedPaths);
        //                    TempData["Error"] = $"فشل في إضافة الصور: {addMediaResult.Message}";
        //                    return View(updateDto);
        //                }

        //                _logger.LogInformation("Successfully added {Count} media files to event", mediaDtos.Count);
        //            }
        //        }

        //        _logger.LogInformation("Calling UpdateEventAsync...");

        //        // تحديث الفعالية
        //        var result = await _eventService.UpdateEventAsync(id, updateDto);

        //        if (result.IsSuccess)
        //        {
        //            _logger.LogInformation("Event updated successfully: {Message}", result.Message);
        //            TempData["Success"] = result.Message;
        //            return RedirectToAction(nameof(Index));
        //        }

        //        _logger.LogError("Failed to update event: {Message}", result.Message);
        //        TempData["Error"] = result.Message;
        //        ModelState.AddModelError("", result.Message);

        //        return View(updateDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating event {Id}", id);
        //        TempData["Error"] = "حدث خطأ غير متوقع أثناء تحديث الفعالية";

        //        // إعادة تحميل بيانات الوسائط في حالة الخطأ
        //        var mediaResult = await _eventService.GetEventMediaAsync(id);
        //        ViewBag.EventMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

        //        return View(updateDto);
        //    }
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, UpdateEventDto updateDto, IFormFile? attachmentFile, List<IFormFile>? mediaFiles, bool removeAttachment = false)
        //{
        //    try
        //    {
        //        _logger.LogInformation("=== Edit POST Started ===");
        //        _logger.LogInformation("Event ID: {Id}", id);

        //        if (id <= 0)
        //        {
        //            _logger.LogWarning("Invalid event ID: {Id}", id);
        //            return NotFound();
        //        }

        //        // إعادة تحميل بيانات الوسائط في حالة فشل النموذج
        //        var mediaResult = await _eventService.GetEventMediaAsync(id);
        //        if (mediaResult.IsSuccess)
        //        {
        //            ViewBag.EventMedia = mediaResult.Data;
        //        }
        //        else
        //        {
        //            ViewBag.EventMedia = new List<MediaDto>();
        //        }

        //        if (!ModelState.IsValid)
        //        {
        //            _logger.LogWarning("ModelState is invalid");
        //            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
        //            {
        //                _logger.LogWarning("Model error: {Error}", error.ErrorMessage);
        //            }

        //            TempData["Error"] = "بيانات النموذج غير صالحة";
        //            return View(updateDto);
        //        }

        //        _logger.LogInformation("ModelState is valid, processing update...");

        //        // الحصول على البيانات الحالية أولاً للحفاظ على المرفق
        //        var currentEventResult = await _eventService.GetEventByIdAsync(id);
        //        if (currentEventResult == null)
        //        {
        //            _logger.LogWarning("Current event not found: {Id}", id);
        //            TempData["Error"] = "الفعالية غير موجودة";
        //            return View(updateDto);
        //        }

        //        var currentEvent = currentEventResult;

        //        // الحفاظ على رابط المرفق الحالي افتراضياً
        //        updateDto.AttachmentPath = currentEvent.AttachmentPath;
        //        _logger.LogInformation("Current attachment path: {Path}", updateDto.AttachmentPath);

        //        // Handle attachment upload/removal
        //        if (attachmentFile != null && attachmentFile.Length > 0)
        //        {
        //            _logger.LogInformation("New attachment file provided: {FileName}, Size: {Size}",
        //                attachmentFile.FileName, attachmentFile.Length);

        //            // Upload new attachment
        //            var attachmentResult = await UploadAttachmentAsync(attachmentFile);
        //            if (attachmentResult.IsSuccess)
        //            {
        //                _logger.LogInformation("Attachment uploaded successfully: {Url}", attachmentResult.Data);
        //                updateDto.AttachmentPath = attachmentResult.Data;

        //                // حذف الملف القديم إذا كان موجوداً
        //                if (!string.IsNullOrEmpty(currentEvent.AttachmentPath))
        //                {
        //                    DeleteAttachmentFile(currentEvent.AttachmentPath);
        //                    _logger.LogInformation("Old attachment deleted: {Path}", currentEvent.AttachmentPath);
        //                }
        //            }
        //            else
        //            {
        //                _logger.LogWarning("Attachment upload failed: {Message}", attachmentResult.Message);
        //                TempData["Error"] = $"فشل رفع الملف المرفق: {attachmentResult.Message}";
        //                // نستمر في العملية بدون تحديث المرفق
        //            }
        //        }
        //        else if (removeAttachment && !string.IsNullOrEmpty(currentEvent.AttachmentPath))
        //        {
        //            _logger.LogInformation("Removing existing attachment: {Path}", currentEvent.AttachmentPath);
        //            // Remove existing attachment
        //            DeleteAttachmentFile(currentEvent.AttachmentPath);
        //            updateDto.AttachmentPath = null;
        //        }

        //        // Handle media files upload - NEW CODE
        //        if (mediaFiles != null && mediaFiles.Any(f => f.Length > 0))
        //        {
        //            _logger.LogInformation("Processing {MediaFileCount} media files", mediaFiles.Count(f => f.Length > 0));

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
        //                    TempData["Error"] = $"فشل رفع الصور: {uploadResult.Message}";
        //                    return View(updateDto);
        //                }
        //            }

        //            if (mediaDtos.Any())
        //            {
        //                var mediaResult0 = await _eventService.AddMultipleMediaToEventAsync(id, mediaDtos);
        //                if (!mediaResult0.IsSuccess)
        //                {
        //                    await RollbackUploadedFilesAsync(uploadedPaths);
        //                    TempData["Error"] = $"فشل في إضافة الصور: {mediaResult.Message}";
        //                    return View(updateDto);
        //                }
        //            }
        //        }

        //        _logger.LogInformation("Calling UpdateEventAsync...");

        //        // تحديث الفعالية
        //        var result = await _eventService.UpdateEventAsync(id, updateDto);

        //        if (result.IsSuccess)
        //        {
        //            _logger.LogInformation("Event updated successfully: {Message}", result.Message);
        //            TempData["Success"] = result.Message;
        //            return RedirectToAction(nameof(Index));
        //        }

        //        _logger.LogError("Failed to update event: {Message}", result.Message);
        //        TempData["Error"] = result.Message;
        //        ModelState.AddModelError("", result.Message);

        //        return View(updateDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating event {Id}", id);
        //        TempData["Error"] = "حدث خطأ غير متوقع أثناء تحديث الفعالية";

        //        // إعادة تحميل بيانات الوسائط في حالة الخطأ
        //        var mediaResult = await _eventService.GetEventMediaAsync(id);
        //        ViewBag.EventMedia = mediaResult.IsSuccess ? mediaResult.Data : new List<MediaDto>();

        //        return View(updateDto);
        //    }
        //}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMediaToEvent(int eventId, List<IFormFile> mediaFiles)
        {
            try
            {
                _logger.LogInformation("=== AddMediaToEvent Started ===");
                _logger.LogInformation("EventId: {EventId}", eventId);
                _logger.LogInformation("MediaFiles Count: {Count}", mediaFiles?.Count ?? 0);

                if (eventId <= 0)
                {
                    _logger.LogWarning("Invalid event ID: {EventId}", eventId);
                    TempData["Error"] = "معرف الفعالية غير صالح";
                    return RedirectToAction(nameof(Edit), new { id = eventId });
                }

                if (mediaFiles == null)
                {
                    _logger.LogWarning("mediaFiles is NULL");
                    TempData["Error"] = "لم يتم استلام أي ملفات";
                    return RedirectToAction(nameof(Edit), new { id = eventId });
                }

                if (!mediaFiles.Any())
                {
                    _logger.LogWarning("mediaFiles is empty");
                    TempData["Error"] = "لم يتم اختيار أي صور";
                    return RedirectToAction(nameof(Edit), new { id = eventId });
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
                            // فشل رفع أحد الملفات → حذف جميع الملفات المرفوعة
                            await RollbackUploadedFilesAsync(uploadedPaths);
                            TempData["Error"] = uploadResult.Message;
                            return RedirectToAction(nameof(Edit), new { id = eventId });
                        }
                    }
                }

                _logger.LogInformation("Calling AddMultipleMediaToEventAsync with {Count} media items", mediaDtos.Count);

                // إضافة الوسائط إلى قاعدة البيانات
                var result = await _eventService.AddMultipleMediaToEventAsync(eventId, mediaDtos);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Media added successfully: {Message}", result.Message);
                    TempData["Success"] = result.Message;
                }
                else
                {
                    _logger.LogError("Failed to add media: {Message}", result.Message);
                    // فشل في قاعدة البيانات → حذف الملفات المرفوعة
                    await RollbackUploadedFilesAsync(uploadedPaths);
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction(nameof(Edit), new { id = eventId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding media to event {EventId}", eventId);
                TempData["Error"] = "حدث خطأ غير متوقع أثناء إضافة الصور";
                return RedirectToAction(nameof(Edit), new { id = eventId });
            }
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddMediaToEvent(int eventId, List<IFormFile> mediaFiles)
        //{
        //    try
        //    {
        //        _logger.LogDebug("Adding media to event {EventId}", eventId);

        //        if (eventId <= 0)
        //        {
        //            TempData["Error"] = "معرف الفعالية غير صالح";
        //            return RedirectToAction(nameof(Edit), new { id = eventId });
        //        }

        //        if (mediaFiles == null || !mediaFiles.Any())
        //        {
        //            TempData["Error"] = "لم يتم اختيار أي صور";
        //            return RedirectToAction(nameof(Edit), new { id = eventId });
        //        }

        //        var mediaDtos = new List<CreateMediaDto>();
        //        var uploadedPaths = new List<string>();

        //        // رفع الملفات
        //        foreach (var file in mediaFiles)
        //        {
        //            if (file != null && file.Length > 0)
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
        //                    TempData["Error"] = uploadResult.Message;
        //                    return RedirectToAction(nameof(Edit), new { id = eventId });
        //                }
        //            }
        //        }

        //        // إضافة الوسائط إلى قاعدة البيانات
        //        var result = await _eventService.AddMultipleMediaToEventAsync(eventId, mediaDtos);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = result.Message;
        //        }
        //        else
        //        {
        //            // فشل في قاعدة البيانات → حذف الملفات المرفوعة
        //            await RollbackUploadedFilesAsync(uploadedPaths);
        //            TempData["Error"] = result.Message;
        //        }

        //        return RedirectToAction(nameof(Edit), new { id = eventId });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error adding media to event {EventId}", eventId);
        //        TempData["Error"] = "حدث خطأ غير متوقع أثناء إضافة الصور";
        //        return RedirectToAction(nameof(Edit), new { id = eventId });
        //    }
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]

        //public async Task<IActionResult> DeleteMediaFromEvent(int eventId, int mediaId)
        //{
        //    try
        //    {
        //        _logger.LogDebug("Deleting media {MediaId} from event {EventId}", mediaId, eventId);

        //        if (eventId <= 0 || mediaId <= 0)
        //        {
        //            TempData["Error"] = "معرف غير صالح";
        //            return RedirectToAction(nameof(Edit), new { id = eventId });
        //        }

        //        var result = await _eventService.DeleteMediaFromEventAsync(mediaId);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = result.Message;
        //        }
        //        else
        //        {
        //            TempData["Error"] = result.Message;
        //        }

        //        return RedirectToAction(nameof(Edit), new { id = eventId });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error deleting media {MediaId} from event {EventId}", mediaId, eventId);
        //        TempData["Error"] = "حدث خطأ غير متوقع أثناء حذف الوسائط";
        //        return RedirectToAction(nameof(Edit), new { id = eventId });
        //    }
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMediaFromEvent(int eventId, int mediaId)
        {
            try
            {
                _logger.LogInformation("DeleteMediaFromEvent called - EventId: {EventId}, MediaId: {MediaId}", eventId, mediaId);

                if (eventId <= 0 || mediaId <= 0)
                {
                    _logger.LogWarning("Invalid IDs - EventId: {EventId}, MediaId: {MediaId}", eventId, mediaId);

                    if (IsAjaxRequest())
                    {
                        return Json(new { success = false, message = "معرف غير صالح" });
                    }
                    TempData["Error"] = "معرف غير صالح";
                    return RedirectToAction(nameof(Edit), new { id = eventId });
                }

                // الحصول على عدد الوسائط الحالي قبل الحذف
                var currentMediaCount = await GetCurrentMediaCount(eventId);

                var result = await _eventService.DeleteMediaFromEventAsync(mediaId);
                _logger.LogInformation("Delete operation result - Success: {Success}, Message: {Message}",
                    result.IsSuccess, result.Message);

                if (result.IsSuccess)
                {
                    // الحصول على عدد الوسائط بعد الحذف
                    var newMediaCount = await GetCurrentMediaCount(eventId);
                    var remainingSlots = 4 - newMediaCount;

                    if (IsAjaxRequest())
                    {
                        return Json(new
                        {
                            success = true,
                            message = result.Message,
                            mediaCount = newMediaCount,        // عدد الصور الحالي
                            remainingSlots = remainingSlots    // عدد الصور المتبقية للإضافة
                        });
                    }
                    TempData["Success"] = result.Message;
                }
                else
                {
                    if (IsAjaxRequest())
                    {
                        return Json(new { success = false, message = result.Message });
                    }
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction(nameof(Edit), new { id = eventId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting media {MediaId} from event {EventId}", mediaId, eventId);

                if (IsAjaxRequest())
                {
                    return Json(new { success = false, message = "حدث خطأ غير متوقع أثناء حذف الوسائط" });
                }
                TempData["Error"] = "حدث خطأ غير متوقع أثناء حذف الوسائط";
                return RedirectToAction(nameof(Edit), new { id = eventId });
            }
        }

        // دالة مساعدة للتحقق من طلب AJAX
        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        // دالة مساعدة للحصول على عدد الوسائط الحالي
        private async Task<int> GetCurrentMediaCount(int eventId)
        {
            var mediaResult = await _eventService.GetEventMediaAsync(eventId);
            return mediaResult.IsSuccess ? mediaResult.Data?.Count ?? 0 : 0;
        }

        // POST: Admin/Events/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Event.Delete)]

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _eventService.DeleteEventAsync(id);
                if (result.IsSuccess)
                {
                    TempData["Success"] = "تم حذف الفعالية بنجاح";
                }
                else
                {
                    TempData["Error"] = result.Message;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting event");
                TempData["Error"] = "حدث خطأ أثناء حذف الفعالية";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<RequestResponse<string>> UploadAttachmentAsync(IFormFile file)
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

                // التحقق من نوع الملف (PDF فقط)
                var allowedExtensions = new[] { ".pdf" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return RequestResponse<string>.BadRequest("نوع الملف غير مسموح. المسموح: PDF فقط");
                }

                // إنشاء اسم فريد للملف
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "events");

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
                var fileUrl = $"/uploads/events/{fileName}";
                return RequestResponse<string>.Ok(fileUrl, "تم رفع الملف بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading attachment");
                return RequestResponse<string>.InternalServerError("حدث خطأ أثناء رفع الملف");
            }
        }
        private void DeleteAttachmentFile(string fileUrl)
        {
            try
            {
                // تحويل الـ URL لمسار فعلي داخل wwwroot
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
                    return RequestResponse<string>.BadRequest("الملف غير صالح");
                }

                // التحقق من حجم الملف
                if (file.Length > 10 * 1024 * 1024) // 10MB
                {
                    return RequestResponse<string>.BadRequest("حجم الصورة يجب أن يكون أقل من 10 ميجابايت");
                }

                // التحقق من نوع الملف
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return RequestResponse<string>.BadRequest("نوع الملف غير مسموح. المسموح: JPG, JPEG, PNG, GIF, BMP, WEBP");
                }

                // إنشاء اسم فريد للملف
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "event-media");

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
                var fileUrl = $"/uploads/event-media/{fileName}";
                return RequestResponse<string>.Ok(fileUrl, "تم رفع الملف بنجاح");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading media file");
                return RequestResponse<string>.InternalServerError("حدث خطأ أثناء رفع الملف");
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
                // تحويل الـ URL لمسار فعلي داخل wwwroot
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