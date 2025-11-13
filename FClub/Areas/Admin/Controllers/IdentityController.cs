using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.Role;
using FClub.Application.Services.User;
using FClub.Domain.DTOS.Roles;
using FClub.Domain.DTOS.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using static FClub.Application.Common.Policies;

namespace FClub.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class IdentityController : Controller
    {
        private readonly IUserService _UserService;
        private readonly IRoleService _roleService;
        public IdentityController( IUserService accountService , IRoleService roleService)
        {
            _UserService= accountService;
            _roleService= roleService;
        }
        [Authorize(Policy = Policies.User.Management)]

        public async Task<IActionResult> Index(
        string searchTerm = "",
        bool? isActive = null,
        string gender = "",
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
        {
            try
            {
                // تكوين كائن الاستعلام (UserQueryParameters)
                var queryParams = new UserQueryParameters
                {
                    SearchTerm = searchTerm,
                    IsActive = isActive,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    SortBy = "UserName",
                    SortOrder = "asc"
                };

                // استدعاء الخدمة مباشرة (بدون HttpClient)
                var result = await _UserService.GetAllUsersAsync(queryParams, cancellationToken);

                if (result.IsSuccess && result.Data != null)
                {
                    // حفظ معايير البحث في ViewBag
                    ViewBag.SearchTerm = searchTerm;
                    ViewBag.IsActive = isActive;
                    ViewBag.Gender = gender;
                    ViewBag.PageNumber = pageNumber;
                    ViewBag.PageSize = pageSize;

                    return View(result.Data);
                }

                TempData["Error"] = result.Message ?? "حدث خطأ أثناء تحميل بيانات المستخدمين";
                return View(new PagedResult<UserResponse>());
            }
            catch (OperationCanceledException)
            {
                //_logger.LogInformation("تم إلغاء العملية من قبل المستخدم");
                TempData["Error"] = "تم إلغاء العملية";
                return View(new PagedResult<UserResponse>());
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "حدث خطأ أثناء تحميل المستخدمين");
                TempData["Error"] = "حدث خطأ غير متوقع أثناء تحميل المستخدمين";
                return View(new PagedResult<UserResponse>());
            }
        }
        // GET: /Users/Details/5
        [Authorize(Policy = Policies.User.Management)]
        public async Task<IActionResult> Details(string id, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "معرف المستخدم مطلوب";
                return RedirectToAction(nameof(Index));
            }

            try
            {
         

                var result = await _UserService.GetUserDetailsAsync(id, cancellationToken);

                if (!result.IsSuccess)
                {
                    TempData["Error"] = "المستخدم غير موجود";
                    return RedirectToAction(nameof(Index));
                }

                return View(result.Data);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error occurred while retrieving user with ID: {UserId}", id);
                TempData["Error"] = "حدث خطأ أثناء جلب بيانات المستخدم";
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpGet]
        [Authorize(Policy = Policies.User.Management)]
        public async Task<IActionResult> Edit(string id, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "معرف المستخدم مطلوب";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var result = await _UserService.GetUserDetailsAsync(id, cancellationToken);

                if (!result.IsSuccess || result.Data == null)
                {
                    TempData["Error"] = result.Message ?? "المستخدم غير موجود أو لا يمكن الوصول إليه";
                    return RedirectToAction(nameof(Index));
                }

                var user = result.Data;

                // جلب جميع الأدوار المتاحة
                var rolesResult = await _roleService.GetAllRolesAsync(cancellationToken);
                var allRoles = rolesResult.IsSuccess ? rolesResult.Data?.Select(r => r.Name).ToList()
                              ?? new List<string>() : new List<string>();

                // تحويل البيانات
                var updateDto = new UpdateUserDTO
                {
                    UserId = id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Phone = user.PhoneNumber,
                    DOB = user.DateOfBirth,

                    isActive = user.IsActive,
                    SelectedRole = user.Roles?.FirstOrDefault() // أول دور فقط
                };

                await LoadViewData(id, user, allRoles, cancellationToken);
                return View(updateDto);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "حدث خطأ أثناء تحميل البيانات";
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.User.Management)]
        public async Task<IActionResult> Edit(UpdateUserDTO model, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(model.UserId))
            {
                TempData["Error"] = "معرف المستخدم مطلوب";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                await ReloadViewData(model.UserId, cancellationToken);
                return View(model);
            }

            try
            {
                // تحديث بيانات المستخدم الأساسية
                var updateResult = await _UserService.UpdateUserAsync(model.UserId, model, cancellationToken);

                if (!updateResult.IsSuccess)
                {
                    var errors = updateResult.Errors?.Any() == true
                        ? string.Join(", ", updateResult.Errors)
                        : updateResult.Message;

                    TempData["Error"] = errors ?? "فشل في تحديث بيانات المستخدم";
                    await ReloadViewData(model.UserId, cancellationToken);
                    return View(model);
                }

                // تحديث دور المستخدم إذا تم اختيار دور جديد
                if (!string.IsNullOrEmpty(model.SelectedRole))
                {
                    var updateRolesRequest = new UpdateUserRolesRequest
                    {
                        UserId = model.UserId,
                        RoleNames = new List<string> { model.SelectedRole }
                    };

                    var roleUpdateResult = await _roleService.UpdateUserRolesAsync(updateRolesRequest, cancellationToken);

                  
                }

                TempData["Success"] = "تم تحديث بيانات المستخدم بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "حدث خطأ غير متوقع أثناء تحديث البيانات";
                await ReloadViewData(model.UserId, cancellationToken);
                return View(model);
            }
        }
        private async Task LoadViewData(string userId, UserResponse user, List<string> allRoles, CancellationToken cancellationToken)
        {
            ViewBag.UserId = userId;
            ViewBag.UserName = user.UserName;
            ViewBag.Email = user.Email;
            ViewBag.CurrentRole = user.Roles?.FirstOrDefault();
            ViewBag.AllRoles = allRoles;
            ViewBag.IsActive = user.IsActive;
            ViewBag.ProfilePictureUrl = user.ProfilePictureUrl; // إذا كان موجوداً
        }

        private async Task ReloadViewData(string userId, CancellationToken cancellationToken)
        {
            try
            {
                var userResult = await _UserService.GetUserDetailsAsync(userId, cancellationToken);
                var rolesResult = await _roleService.GetAllRolesAsync(cancellationToken);

                if (userResult.IsSuccess && userResult.Data != null)
                {
                    var user = userResult.Data;
                    var allRoles = rolesResult.IsSuccess ? rolesResult.Data?.Select(r => r.Name).ToList()
                                 ?? new List<string>() : new List<string>();

                    await LoadViewData(userId, user, allRoles, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                // نستمر حتى لو فشل تحميل البيانات الإضافية
            }
        }

        //// POST: /Users/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(string id, UpdateUserDTO model, CancellationToken cancellationToken = default)
        //{
        //    if (string.IsNullOrEmpty(id))
        //    {
        //        TempData["Error"] = "معرف المستخدم مطلوب";
        //        return RedirectToAction(nameof(Index));
        //    }

        //    if (!ModelState.IsValid)
        //    {
        //        ViewBag.UserId = id;
        //        return View(model);
        //    }

        //    try
        //    {
        //        var result = await _UserService.UpdateUserAsync(id, model, cancellationToken);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = result.Message;
        //            return RedirectToAction(nameof(Details), new { id });
        //        }

        //        foreach (var error in result.Errors)
        //        {
        //            ModelState.AddModelError(string.Empty, error);
        //        }

        //        ViewBag.UserId = id;
        //        return View(model);
        //    }
        //    catch (Exception ex)
        //    {
        //        //_logger.LogError(ex, "Error occurred while updating user with ID: {UserId}", id);
        //        TempData["Error"] = "حدث خطأ أثناء تحديث بيانات المستخدم";
        //        ViewBag.UserId = id;
        //        return View(model);
        //    }
        //}

        // POST: /Users/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Authorize(Roles = "Admin,SuperAdmin")]
        [Authorize(Policy = Policies.User.Management)]

        public async Task<IActionResult> Deactivate(string id, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "معرف المستخدم مطلوب";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var result = await _UserService.SoftDeleteUserAsync(id, cancellationToken);

                if (result.IsSuccess)
                {
                    TempData["Success"] = result.Message;
                }
                else
                {
                    TempData["Error"] = result.Message;
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error occurred while deactivating user with ID: {UserId}", id);
                TempData["Error"] = "حدث خطأ أثناء إلغاء تنشيط المستخدم";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Users/Activate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.User.Management)]

        //[Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Activate(string id, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "معرف المستخدم مطلوب";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var result = await _UserService.RestorUserAsync(id, cancellationToken);

                if (result.IsSuccess)
                {
                    TempData["Success"] = result.Message;
                }
                else
                {
                    TempData["Error"] = result.Message;
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error occurred while activating user with ID: {UserId}", id);
                TempData["Error"] = "حدث خطأ أثناء إعادة تنشيط المستخدم";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Users/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.User.Management)]
        public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Error"] = "معرف المستخدم مطلوب";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var result = await _UserService.RemoveUserAsync(id, cancellationToken);

                if (result.IsSuccess)
                {
                    TempData["Success"] = result.Message;
                }
                else
                {
                    TempData["Error"] = result.Message;
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error occurred while deleting user with ID: {UserId}", id);
                TempData["Error"] = "حدث خطأ أثناء حذف المستخدم";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Users/Search
        [Authorize(Policy = Policies.User.Management)]
        public IActionResult Search()
        {
            return View();
        }

        // POST: /Users/Search
        [HttpPost]

        [Authorize(Policy = Policies.User.Management)]

        public IActionResult Search(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                TempData["Error"] = "يرجى إدخال مصطلح البحث";
                return View();
            }

            return RedirectToAction(nameof(Index), new UserQueryParameters { SearchTerm = searchTerm });
        }

        // GET: /Users/Profile
        [Authorize(Policy = Policies.User.Management)]

        public async Task<IActionResult> Profile(CancellationToken cancellationToken = default)
        {
            try
            {
                // الحصول على معرف المستخدم الحالي من الـ Claim
                var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(currentUserId))
                {
                    TempData["Error"] = "لم يتم العثور على بيانات المستخدم الحالي";
                    return RedirectToAction("Index", "Home");
                }

                var queryParams = new UserQueryParameters
                {
                    PageNumber = 1,
                    PageSize = 1,
                    SearchTerm = currentUserId
                };

                var result = await _UserService.GetAllUsersAsync(queryParams, cancellationToken);

                if (!result.IsSuccess || result.Data?.Items == null || !result.Data.Items.Any())
                {
                    TempData["Error"] = "المستخدم غير موجود";
                    return RedirectToAction("Index", "Home");
                }

                var user = result.Data.Items.First();
                return View(user);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error occurred while retrieving user profile");
                TempData["Error"] = "حدث خطأ أثناء جلب بيانات الملف الشخصي";
                return RedirectToAction("Index", "Home");
            }
        }

    }
}
