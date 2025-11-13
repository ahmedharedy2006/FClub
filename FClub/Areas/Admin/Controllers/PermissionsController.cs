using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.Policy;
using FClub.Application.Services.Role;
using FClub.Domain.DTOS.Roles.Permassion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class PermissionsController : Controller
    {
        private readonly IPolicyService _policyService;
        private readonly IRoleService _roleService;
        private readonly IAppLocalizer _localizer;
        private readonly ILogger<PermissionsController> _logger;

        public PermissionsController(
            IPolicyService policyService,
            IRoleService roleService,
            IAppLocalizer localizer,
            ILogger<PermissionsController> logger)
        {
            _policyService = policyService;
            _roleService = roleService;
            _localizer = localizer;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    TempData["Error"] = _localizer["RoleIdRequired"];
                    return RedirectToAction("Index", "Roles");
                }

                // جلب بيانات الدور
                var roleResult = await _roleService.GetRoleByIdAsync(id);
                if (!roleResult.IsSuccess)
                {
                    TempData["Error"] = roleResult.Message;
                    return RedirectToAction("Index", "Roles");
                }

                // جلب الصلاحيات الحالية للدور
                var permissionsResult = await _policyService.GetPermissionsByRoleAsync(id);
                var currentPermissions = permissionsResult.IsSuccess ?
                    permissionsResult.Data.Select(p => p.Value).ToList() : new List<string>();

                // جلب جميع الصلاحيات المتاحة
                var allPermissionsResult = await _policyService.GetAllPermissionsFromUserClaimsAsync();
                var allPermissions = allPermissionsResult.IsSuccess ? allPermissionsResult.Data : new List<string>();

                // إنشاء نموذج الصلاحيات مع تحديد المملوكة
                var permissionViewModels = allPermissions.Select(permission => new PermissionViewModel
                {
                    Value = permission,
                    DisplayName = permission, // يمكنك تعديل هذا ليكون اسم معروض أفضل
                    IsSelected = currentPermissions.Contains(permission)
                }).ToList();

                var viewModel = new RolePermissionsViewModel
                {
                    RoleId = id,
                    RoleName = roleResult.Data.Name,
                    SelectedPermissions = currentPermissions,
                    Permissions = permissionViewModels // تغيير الاسم ليكون أكثر وضوحاً
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["LoadPermissionsPageError"], id);
                TempData["Error"] = _localizer["SystemError"];
                return RedirectToAction("Index", "Roles");
            }
        }

        [HttpPost]
        //[Authorize(Policy = "ManagePermissions")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> UpdatePermissions(RolePermissionsViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = _localizer["InvalidData"];
                    return RedirectToAction("Index", new { id = model.RoleId });
                }

                // تحديث صلاحيات الدور
                var result = await _policyService.UpdateRolePermissionsAsync(
                    model.RoleId,
                    model.SelectedPermissions ?? new List<string>());

                if (result.IsSuccess)
                {
                    TempData["Success"] = result.Message;
                }
                else
                {
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction("Index", new { id = model.RoleId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["UpdatePermissionsError"], model.RoleId);
                TempData["Error"] = _localizer["SystemError"];
                return RedirectToAction("Index", "Roles", new { id = model.RoleId });
            }
        }

        [HttpPost]
        //[Authorize(Policy = "ManagePermissions")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddPermission(string roleId, string permission)
        {
            try
            {
                if (string.IsNullOrEmpty(roleId) || string.IsNullOrEmpty(permission))
                {
                    TempData["Error"] = _localizer["RoleIdAndPermissionRequired"];
                    return RedirectToAction("Index", new { id = roleId });
                }

                var result = await _policyService.AddPermissionToRoleAsync(roleId, permission);

                if (result.IsSuccess)
                {
                    TempData["Success"] = result.Message;
                }
                else
                {
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction("Index", new { id = roleId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["AddPermissionError"], permission, roleId);
                TempData["Error"] = _localizer["SystemError"];
                return RedirectToAction("Index", new { id = roleId });
            }
        }

        [HttpPost]
        //[Authorize(Policy = "ManagePermissions")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> RemovePermission(string roleId, string permission)
        {
            try
            {
                if (string.IsNullOrEmpty(roleId) || string.IsNullOrEmpty(permission))
                {
                    TempData["Error"] = _localizer["RoleIdAndPermissionRequired"];
                    return RedirectToAction("Index", new { id = roleId });
                }

                var result = await _policyService.RemovePermissionFromRoleAsync(roleId, permission);

                if (result.IsSuccess)
                {
                    TempData["Success"] = result.Message;
                }
                else
                {
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction("Index", new { id = roleId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["RemovePermissionError"], permission, roleId);
                TempData["Error"] = _localizer["SystemError"];
                return RedirectToAction("Index", new { id = roleId });
            }
        }

        [HttpPost]
        //[Authorize(Policy = "ManagePermissions")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> ClearAllPermissions(string roleId)
        {
            try
            {
                if (string.IsNullOrEmpty(roleId))
                {
                    TempData["Error"] = _localizer["RoleIdRequired"];
                    return RedirectToAction("Index", new { id = roleId });
                }

                var result = await _policyService.ClearAllPermissionsFromRoleAsync(roleId);

                if (result.IsSuccess)
                {
                    TempData["Success"] = result.Message;
                }
                else
                {
                    TempData["Error"] = result.Message;
                }

                return RedirectToAction("Index", new { id = roleId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["ClearAllPermissionsError"], roleId);
                TempData["Error"] = _localizer["SystemError"];
                return RedirectToAction("Index", new { id = roleId });
            }
        }

        // دالة مساعدة لتجميع الصلاحيات في مجموعات
        private List<PermissionGroup> GroupPermissions(List<string> allPermissions, List<string> currentPermissions)
        {
            var groups = new Dictionary<string, PermissionGroup>();

            foreach (var permission in allPermissions)
            {
                var parts = permission.Split('-');
                var groupName = parts.Length > 1 ? parts[0].Trim() : _localizer["General"];
                var displayName = parts.Length > 1 ? permission : permission;

                if (!groups.ContainsKey(groupName))
                {
                    groups[groupName] = new PermissionGroup { GroupName = groupName };
                }

                groups[groupName].Permissions.Add(new PermissionItem
                {
                    Value = permission,
                    DisplayName = displayName,
                    IsSelected = currentPermissions.Contains(permission)
                });
            }

            return groups.Values.ToList();
        }
    }
}