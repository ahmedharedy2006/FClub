using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.Role;
using FClub.Domain.DTOS.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Admin.Controllers
{
    //[Authorize
     [Area("Admin")]
    //[Authorize(Roles = Policies.Role.Management)]

    public class RolesController : Controller
    {
        private readonly IRoleService _roleService;
        private readonly IAppLocalizer _localizer;
        private readonly ILogger<RolesController> _logger;

        public RolesController(
            IRoleService roleService,
            IAppLocalizer localizer,
            ILogger<RolesController> logger)
        {
            _roleService = roleService;
            _localizer = localizer;
            _logger = logger;
        }

        //[HttpGet]
        ////[Authorize(Policy = "ViewRoles")]
        //public async Task<IActionResult> Index()
        //{
        //    try
        //    {
        //        var result = await _roleService.GetAllRolesAsync();
        //        if (!result.IsSuccess)
        //        {
        //            TempData["Error"] = result.Message;
        //            return View(new List<IdentityRole>());
        //        }

        //        return View(result.Data);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving roles");
        //        TempData["Error"] = _localizer["SystemError"];
        //        return View(new List<IdentityRole>());
        //    }
        //}
        [HttpGet]
        [Authorize(Policy = Policies.Role.Management)]

        public async Task<IActionResult> Index(string? id)
        {
            try
            {
                var result = await _roleService.GetAllRolesAsync();

                if (!result.IsSuccess)
                {
                    TempData["Error"] = result.Message;
                    return View(new List<IdentityRole>());
                }

                // في حالة التعديل
                if (!string.IsNullOrEmpty(id))
                {
                    var roleResult = await _roleService.GetRoleByIdAsync(id);
                    if (roleResult.IsSuccess && roleResult.Data != null)
                    {
                        ViewBag.RoleId = roleResult.Data.Id;
                        ViewBag.RoleName = roleResult.Data.Name;
                    }
                    else
                    {
                        TempData["Error"] = roleResult.Message;
                    }
                }

                return View(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving roles");
                TempData["Error"] = _localizer["SystemError"];
                return View(new List<IdentityRole>());
            }
        }
        //[HttpPost]
        ////[Authorize(Policy = "CreateRoles")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(AddRoleDTO model)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            var errors = ModelState.Values
        //                .SelectMany(v => v.Errors)
        //                .Select(e => e.ErrorMessage)
        //                .ToList();

        //            TempData["Error"] = string.Join(", ", errors);
        //            return RedirectToAction(nameof(Index));
        //        }

        //        var result = await _roleService.AddNewRoleAsync(model);

        //        if (result.IsSuccess)
        //        {
        //            TempData["Success"] = result.Message;
        //        }
        //        else
        //        {
        //            TempData["Error"] = string.Join(", ", result.Errors ?? new List<string> { result.Message });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error creating role");
        //        TempData["Error"] = _localizer["SystemError"];
        //    }

        //    return RedirectToAction(nameof(Index));
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Role.Management)]


        public async Task<IActionResult> Create(AddRoleDTO model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "البيانات غير صحيحة";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(model.Id))
                {
                    EditRoleRequest request = new EditRoleRequest
                    {
                        NewRoleName = model.RoleName,
                        RoleId = model.Id

                    };
                      // تعديل
                      var updateResult = await _roleService.EditRoleAsync(request);
                    TempData[updateResult.IsSuccess ? "Success" : "Error"] = updateResult.Message;
                }
                else
                {
                    // إضافة
                    var createResult = await _roleService.AddNewRoleAsync(model);
                    TempData[createResult.IsSuccess ? "Success" : "Error"] = createResult.Message;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating or updating role");
                TempData["Error"] = _localizer["SystemError"];
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [Authorize(Policy = Policies.Role.Management)]

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    TempData["Error"] = _localizer["RoleIdRequired"];
                    return RedirectToAction(nameof(Index));
                }

                var result = await _roleService.DeleteRoleAsync(id); // ✅ تم إضافة await هنا

                if (!result.IsSuccess)
                {
                    TempData["Error"] = string.Join(", ", result.Errors);
                }
                else
                {
                    TempData["Success"] = _localizer["RoleDeletedSuccessfully"];
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting role");
                TempData["Error"] = _localizer["SystemError"];
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Policy = Policies.Role.Management)]

        //[Authorize(Policy = "EditRoles")]
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    TempData["Error"] = _localizer["RoleIdRequired"];
                    return RedirectToAction(nameof(Index));
                }
                var role = _roleService.GetRoleByIdAsync(id);
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving role for edit");
                TempData["Error"] = _localizer["SystemError"];
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        //[Authorize(Roles = Policies.Role.Management)]

        //[Authorize(Policy = "ManagePermissions")]
        [Authorize(Policy = Policies.Role.Management)]

        public async Task<IActionResult> Permissions(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    TempData["Error"] = _localizer["RoleIdRequired"];
                    return RedirectToAction(nameof(Index));
                }

                // Note: You would implement permission management view here
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving role permissions");
                TempData["Error"] = _localizer["SystemError"];
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
