using FClub.Application.Common;
using FClub.Application.Services.Role;
using FClub.Domain.DTOS.Policy;
using FClub.Infrastructure.Data;
using FClub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FClub.Application.Services.Policy
{
    public class PolicyService : IPolicyService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<Admin> _userManager;
        private readonly ILogger<RoleService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly AppDbContext _dbcontext;
        public PolicyService(RoleManager<IdentityRole> roleManager, UserManager<Admin> userManager , ILogger<RoleService> logger , IAppLocalizer localizer , AppDbContext dbcontext)
        {
            _dbcontext=dbcontext;
            _userManager=userManager;
            _roleManager=roleManager;
            _logger=logger;
            _localizer=localizer;
        }
        // 🔹 إضافة Claim (صلاحية) إلى دور
        public async Task<RequestResponse<bool>> AddPermissionToRoleAsync(
            string roleId,
            string permission,
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    _logger.LogWarning(_localizer["RoleNotFound"], roleId);
                    return RequestResponse<bool>.NotFound(_localizer["Roles.RoleNotFound"]);
                }

                // التحقق إذا كانت الصلاحية موجودة مسبقاً
                var existingClaims = await _roleManager.GetClaimsAsync(role);
                if (existingClaims.Any(c => c.Type == "Permission" && c.Value == permission))
                {
                    _logger.LogWarning(_localizer["PermissionAlreadyAssigned"], permission, role.Name);
                    return RequestResponse<bool>.BadRequest(_localizer["PermissionAlreadyAssigned"]);
                }

                var result = await _roleManager.AddClaimAsync(role, new Claim("Permission", permission));

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    _logger.LogWarning(_localizer["AddPermissionFailed"],
                        permission, role.Name, string.Join(", ", errors));
                    return RequestResponse<bool>.Fail("", errors);
                }

                _logger.LogInformation(_localizer["PermissionAddedSuccessfully"], permission, role.Name);
                return RequestResponse<bool>.Ok(
                    data: true,
                    message: _localizer["PermissionAddedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"]);
                return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["SystemError"]);
                return RequestResponse<bool>.InternalServerError(_localizer["SystemError"]);
            }
        }

        // 🔹 حذف Claim (صلاحية) من دور
        public async Task<RequestResponse<bool>> RemovePermissionFromRoleAsync(
            string roleId,
            string permission,
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    _logger.LogWarning(_localizer["Roles.RoleNotFound"], roleId);
                    return RequestResponse<bool>.NotFound(_localizer["Roles.RoleNotFound"]);
                }

                var claims = await _roleManager.GetClaimsAsync(role);
                var claimToRemove = claims.FirstOrDefault(c => c.Type == "Permission" && c.Value == permission);

                if (claimToRemove == null)
                {
                    _logger.LogWarning(_localizer["Roles.PermissionNotFound"], permission, role.Name);
                    return RequestResponse<bool>.NotFound(_localizer["Roles.PermissionNotFound"]);
                }

                var result = await _roleManager.RemoveClaimAsync(role, claimToRemove);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    _logger.LogWarning(_localizer["Roles.RemovePermissionFailed"],
                        permission, role.Name, string.Join(", ", errors));
                    return RequestResponse<bool>.Fail("", errors);
                }

                _logger.LogInformation(_localizer["Roles.PermissionRemovedSuccessfully"], permission, role.Name);
                return RequestResponse<bool>.Ok(
                    data: true,
                    message: _localizer["Roles.PermissionRemovedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"]);
                return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["Roles.SystemError"]);
                return RequestResponse<bool>.InternalServerError(_localizer["Roles.SystemError"]);
            }
        }

        // 🔹 الحصول على جميع Claims (الصلاحيات) لدور معين
        public async Task<RequestResponse<List<ClaimDTO>>> GetPermissionsByRoleAsync(
            string roleId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    _logger.LogWarning(_localizer["Roles.RoleNotFound"], roleId);
                    return RequestResponse<List<ClaimDTO>>.NotFound(_localizer["Roles.RoleNotFound"]);
                }

                var claims = await _roleManager.GetClaimsAsync(role);
                var permissionClaims = claims.Where(c => c.Type == "Permission").ToList();

                var result = permissionClaims.Select(c => new ClaimDTO
                {
                    Type = c.Type,
                    Value = c.Value,
                    Issuer = c.Issuer
                }).ToList();

                _logger.LogInformation(_localizer["Roles.PermissionsRetrievedSuccessfully"], role.Name, result.Count);
                return RequestResponse<List<ClaimDTO>>.Ok(
                    data: result,
                    message: _localizer["Roles.PermissionsRetrievedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"]);
                return RequestResponse<List<ClaimDTO>>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["Roles.SystemError"]);
                return RequestResponse<List<ClaimDTO>>.InternalServerError(_localizer["Roles.SystemError"]);
            }
        }
        //public async Task<RequestResponse<bool>> UpdateRolePermissionAsync(
        // string roleId,
        // string oldPermission,
        // string newPermission,
        // CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        cancellationToken.ThrowIfCancellationRequested();

        //        var role = await _roleManager.FindByIdAsync(roleId);
        //        if (role == null)
        //        {
        //            _logger.LogWarning(_localizer["Roles.RoleNotFound"], roleId);
        //            return RequestResponse<bool>.NotFound(_localizer["Roles.RoleNotFound"]);
        //        }

        //        var claims = await _roleManager.GetClaimsAsync(role);
        //        var oldClaim = claims.FirstOrDefault(c => c.Type == "Permission" && c.Value == oldPermission);

        //        if (oldClaim == null)
        //        {
        //            _logger.LogWarning(_localizer["Roles.PermissionNotFound"], oldPermission, role.Name);
        //            return RequestResponse<bool>.NotFound(_localizer["Roles.PermissionNotFound"]);
        //        }

        //        // التحقق إذا كانت الصلاحية الجديدة موجودة مسبقاً
        //        if (claims.Any(c => c.Type == "Permission" && c.Value == newPermission))
        //        {
        //            _logger.LogWarning(_localizer["Roles.PermissionAlreadyAssigned"], newPermission, role.Name);
        //            return RequestResponse<bool>.BadRequest(_localizer["Roles.PermissionAlreadyAssigned"]);
        //        }

        //        // حذف الصلاحية القديمة وإضافة الجديدة
        //        var removeResult = await _roleManager.RemoveClaimAsync(role, oldClaim);
        //        if (!removeResult.Succeeded)
        //        {
        //            var errors = removeResult.Errors.Select(e => e.Description).ToList();
        //            _logger.LogWarning(_localizer["Roles.RemovePermissionFailed"],
        //                oldPermission, role.Name, string.Join(", ", errors));
        //            return RequestResponse<bool>.Fail("", errors);
        //        }

        //        var addResult = await _roleManager.AddClaimAsync(role, new Claim("Permission", newPermission));
        //        if (!addResult.Succeeded)
        //        {
        //            var errors = addResult.Errors.Select(e => e.Description).ToList();
        //            _logger.LogWarning(_localizer["Roles.AddPermissionFailed"],
        //                newPermission, role.Name, string.Join(", ", errors));

        //            // محاولة استعادة الصلاحية القديمة في حالة الفشل
        //            await _roleManager.AddClaimAsync(role, oldClaim);
        //            return RequestResponse<bool>.Fail("", errors);
        //        }

        //        _logger.LogInformation(_localizer["Roles.PermissionUpdatedSuccessfully"], oldPermission, newPermission, role.Name);
        //        return RequestResponse<bool>.Ok(
        //            data: true,
        //            message: _localizer["Roles.PermissionUpdatedSuccessfully"]
        //        );
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        _logger.LogInformation(_localizer["OperationCancelled"]);
        //        return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, _localizer["Roles.SystemError"]);
        //        return RequestResponse<bool>.InternalServerError(_localizer["Roles.SystemError"]);
        //    }
        //}

        // 🔹 الحصول على جميع أنواع الصلاحيات المتاحة (يمكن جلبها من مصدر ثابت أو تكوين)
        public async Task<RequestResponse<List<string>>> GetAllPermissionsFromUserClaimsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var allPermissions = await _dbcontext.UserClaims
                    .Where(c => c.ClaimType == "Permission")
                    .Select(c => c.ClaimValue)
                    .Distinct()
                    .OrderBy(p => p)
                    .ToListAsync(cancellationToken);

                _logger.LogInformation("Retrieved {Count} permissions from AspNetUserClaims", allPermissions.Count);

                return RequestResponse<List<string>>.Ok(
                    data: allPermissions,
                    message: _localizer["Permissions.RetrievedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"]);
                return RequestResponse<List<string>>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["Permissions.SystemError"]);
                return RequestResponse<List<string>>.InternalServerError(_localizer["Permissions.SystemError"]);
            }
        }

        // 🔹 تحديث Claim (صلاحية) لدور


        // 🔹 تفريغ جميع Claims (الصلاحيات) من دور
        public async Task<RequestResponse<bool>> ClearAllPermissionsFromRoleAsync(
            string roleId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    _logger.LogWarning(_localizer["Roles.RoleNotFound"], roleId);
                    return RequestResponse<bool>.NotFound(_localizer["Roles.RoleNotFound"]);
                }

                var claims = await _roleManager.GetClaimsAsync(role);
                var permissionClaims = claims.Where(c => c.Type == "Permission").ToList();

                if (!permissionClaims.Any())
                {
                    _logger.LogInformation(_localizer["Roles.NoPermissionsToClear"], role.Name);
                    return RequestResponse<bool>.Ok(
                        data: true,
                        message: _localizer["Roles.NoPermissionsToClear"]
                    );
                }

                foreach (var claim in permissionClaims)
                {
                    var result = await _roleManager.RemoveClaimAsync(role, claim);
                    if (!result.Succeeded)
                    {
                        var errors = result.Errors.Select(e => e.Description).ToList();
                        _logger.LogWarning(_localizer["Roles.ClearPermissionsFailed"],
                            role.Name, string.Join(", ", errors));
                        return RequestResponse<bool>.Fail("", errors);
                    }
                }

                _logger.LogInformation(_localizer["Roles.AllPermissionsClearedSuccessfully"],
                    permissionClaims.Count, role.Name);

                return RequestResponse<bool>.Ok(
                    data: true,
                    message: _localizer["Roles.AllPermissionsClearedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"]);
                return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["Roles.SystemError"]);
                return RequestResponse<bool>.InternalServerError(_localizer["Roles.SystemError"]);
            }
        }

        // 🔹 التحقق مما إذا كان الدور يحتوي على Claim (صلاحية) معينة
        public async Task<RequestResponse<bool>> RoleHasPermissionAsync(
            string roleId,
            string permission,
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    _logger.LogWarning(_localizer["Roles.RoleNotFound"], roleId);
                    return RequestResponse<bool>.NotFound(_localizer["Roles.RoleNotFound"]);
                }

                var claims = await _roleManager.GetClaimsAsync(role);
                var hasPermission = claims.Any(c => c.Type == "Permission" && c.Value == permission);

                _logger.LogInformation("Checked if role {RoleName} has permission {Permission}: {Result}",
                    role.Name, permission, hasPermission);

                return RequestResponse<bool>.Ok(
                    data: hasPermission,
                    message: hasPermission
                        ? _localizer["Roles.RoleHasPermission"]
                        : _localizer["Roles.RoleDoesNotHavePermission"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"]);
                return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["Roles.SystemError"]);
                return RequestResponse<bool>.InternalServerError(_localizer["Roles.SystemError"]);
            }
        }

        // 🔹 نسخ جميع Claims (الصلاحيات) من دور إلى آخر
        public async Task<RequestResponse<bool>> CopyPermissionsFromRoleAsync(
            string sourceRoleId,
            string targetRoleId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var sourceRole = await _roleManager.FindByIdAsync(sourceRoleId);
                var targetRole = await _roleManager.FindByIdAsync(targetRoleId);

                if (sourceRole == null)
                {
                    _logger.LogWarning(_localizer["Roles.SourceRoleNotFound"], sourceRoleId);
                    return RequestResponse<bool>.NotFound(_localizer["Roles.SourceRoleNotFound"]);
                }

                if (targetRole == null)
                {
                    _logger.LogWarning(_localizer["Roles.TargetRoleNotFound"], targetRoleId);
                    return RequestResponse<bool>.NotFound(_localizer["Roles.TargetRoleNotFound"]);
                }

                var sourceClaims = await _roleManager.GetClaimsAsync(sourceRole);
                var sourcePermissions = sourceClaims.Where(c => c.Type == "Permission").ToList();

                if (!sourcePermissions.Any())
                {
                    _logger.LogWarning(_localizer["Roles.NoPermissionsInSourceRole"], sourceRole.Name);
                    return RequestResponse<bool>.BadRequest(_localizer["Roles.NoPermissionsInSourceRole"]);
                }

                var targetClaims = await _roleManager.GetClaimsAsync(targetRole);
                var targetPermissions = targetClaims.Where(c => c.Type == "Permission").Select(c => c.Value).ToList();

                // إضافة الصلاحيات الجديدة فقط
                var permissionsToAdd = sourcePermissions.Where(sp => !targetPermissions.Contains(sp.Value)).ToList();

                if (!permissionsToAdd.Any())
                {
                    _logger.LogInformation(_localizer["Roles.NoNewPermissionsToAdd"]);
                    return RequestResponse<bool>.Ok(
                        data: true,
                        message: _localizer["Roles.NoNewPermissionsToAdd"]
                    );
                }

                foreach (var claim in permissionsToAdd)
                {
                    var result = await _roleManager.AddClaimAsync(targetRole, claim);
                    if (!result.Succeeded)
                    {
                        var errors = result.Errors.Select(e => e.Description).ToList();
                        _logger.LogWarning(_localizer["Roles.CopyPermissionsFailed"],
                            sourceRole.Name, targetRole.Name, string.Join(", ", errors));
                        return RequestResponse<bool>.Fail("", errors);
                    }
                }

                _logger.LogInformation(_localizer["Roles.PermissionsCopiedSuccessfully"],
                    sourceRole.Name, targetRole.Name, permissionsToAdd.Count);

                return RequestResponse<bool>.Ok(
                    data: true,
                    message: _localizer["Roles.PermissionsCopiedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"]);
                return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["Roles.SystemError"]);
                return RequestResponse<bool>.InternalServerError(_localizer["Roles.SystemError"]);
            }
        }
        // 🔹 تحديث مجموعة Claims (الصلاحيات) للدور (استبدال كامل)
        public async Task<RequestResponse<bool>> UpdateRolePermissionsAsync(
            string roleId,
            List<string> permissions,
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    _logger.LogWarning(_localizer["Roles.RoleNotFound"], roleId);
                    return RequestResponse<bool>.NotFound(_localizer["Roles.RoleNotFound"]);
                }

                var currentClaims = await _roleManager.GetClaimsAsync(role);
                var currentPermissions = currentClaims.Where(c => c.Type == "Permission").ToList();

                // حذف الصلاحيات الحالية
                foreach (var claim in currentPermissions)
                {
                    var result = await _roleManager.RemoveClaimAsync(role, claim);
                    if (!result.Succeeded)
                    {
                        var errors = result.Errors.Select(e => e.Description).ToList();
                        _logger.LogWarning(_localizer["Roles.RemovePermissionFailed"],
                            claim.Value, role.Name, string.Join(", ", errors));
                        return RequestResponse<bool>.Fail("", errors);
                    }
                }

                // إضافة الصلاحيات الجديدة
                foreach (var permission in permissions)
                {
                    var result = await _roleManager.AddClaimAsync(role, new Claim("Permission", permission));
                    if (!result.Succeeded)
                    {
                        var errors = result.Errors.Select(e => e.Description).ToList();
                        _logger.LogWarning(_localizer["Roles.AddPermissionFailed"],
                            permission, role.Name, string.Join(", ", errors));
                        return RequestResponse<bool>.Fail("", errors);
                    }
                }

                _logger.LogInformation(_localizer["Roles.PermissionsUpdatedSuccessfully"],
                    role.Name, permissions.Count);

                return RequestResponse<bool>.Ok(
                    data: true,
                    message: _localizer["Roles.PermissionsUpdatedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"]);
                return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["Roles.SystemError"]);
                return RequestResponse<bool>.InternalServerError(_localizer["Roles.SystemError"]);
            }
        }

        // 🔹 الحصول على إحصائيات الصلاحيات للأدوار
        public async Task<RequestResponse<RolePermissionsStatistics>> GetRolePermissionsStatisticsAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var roles = await _roleManager.Roles.ToListAsync(cancellationToken);
                var statistics = new List<RolePermissionStat>();

                foreach (var role in roles)
                {
                    var claims = await _roleManager.GetClaimsAsync(role);
                    var permissions = claims.Where(c => c.Type == "Permission").ToList();

                    statistics.Add(new RolePermissionStat
                    {
                        RoleName = role.Name,
                        RoleId = role.Id,
                        PermissionsCount = permissions.Count,
                        Permissions = permissions.Select(p => p.Value).ToList()
                    });
                }

                var result = new RolePermissionsStatistics
                {
                    TotalRoles = roles.Count,
                    RolesWithPermissions = statistics.Count(s => s.PermissionsCount > 0),
                    RolesWithoutPermissions = statistics.Count(s => s.PermissionsCount == 0),
                    RoleStats = statistics
                };

                _logger.LogInformation("Retrieved role permissions statistics successfully");
                return RequestResponse<RolePermissionsStatistics>.Ok(
                    data: result,
                    message: _localizer["Roles.PermissionsStatisticsRetrieved"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"]);
                return RequestResponse<RolePermissionsStatistics>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["Roles.SystemError"]);
                return RequestResponse<RolePermissionsStatistics>.InternalServerError(_localizer["Roles.SystemError"]);
            }
        }
        public async Task InitializePoliciesAsync()
        {
            var allPolicies = Policies.GetAllPolicies();
            var roles = await _roleManager.Roles.ToListAsync();


            foreach (var role in roles)
            {
                var roleClaims = await _roleManager.GetClaimsAsync(role);

                foreach (var policy in allPolicies)
                {
                    if (!roleClaims.Any(c => c.Type == "Permission" && c.Value == policy))
                    {
                        await _roleManager.AddClaimAsync(role, new Claim("Permission", policy));
                    }
                }
            }
        }
    }
}
