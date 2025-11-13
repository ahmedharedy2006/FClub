using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.Policy;
using FClub.Domain.DTOS.Roles;
using FClub.Infrastructure.Data;
using FClub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Services.Role
{
    public class RoleService: IRoleService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<Admin> _userManager;
        private readonly ILogger<RoleService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly AppDbContext _dbcontext;

        public RoleService(
            AppDbContext context,
            RoleManager<IdentityRole> roleManager,
            UserManager<Admin> userManager,
            ILogger<RoleService> logger,
            IAppLocalizer localizer)
        {
            _dbcontext = context;
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
            _localizer = localizer;
        }
     
        public async Task<RequestResponse<IdentityRole>> GetRoleByIdAsync(string roleId, CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    _logger.LogWarning(_localizer["RoleNotFound"], roleId);
                    return RequestResponse<IdentityRole>.NotFound(_localizer["RoleNotFound"]);
                }

                return RequestResponse<IdentityRole>.Ok(role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving role by ID");
                return RequestResponse<IdentityRole>.InternalServerError(_localizer["SystemError"]);
            }
        }

        public async Task<RequestResponse<bool>> DeleteRoleAsync(string roleId, CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    _logger.LogWarning(_localizer["RoleNotFound"], roleId);
                    return RequestResponse<bool>.NotFound(_localizer["RoleNotFound"]);
                }

                // Check if role is super admin
                if (role.Name.Equals("super admin", StringComparison.OrdinalIgnoreCase))
                {
                    return RequestResponse<bool>.BadRequest(_localizer["CannotDeleteSuperAdmin"]);
                }

                var result = await _roleManager.DeleteAsync(role);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return RequestResponse<bool>.Fail("", errors);
                }

                return RequestResponse<bool>.Ok(true, _localizer["RoleDeletedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting role");
                return RequestResponse<bool>.InternalServerError(_localizer["SystemError"]);
            }
        }

        //Get All Toles
        public async Task<RequestResponse<IEnumerable<IdentityRole>>> GetAllRolesAsync(
          CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var roles = await _roleManager.Roles.ToListAsync(cancellationToken);

                _logger.LogInformation("Retrieved all roles successfully");
                return RequestResponse<IEnumerable<IdentityRole>>.Ok(
                    data: roles,
                    message: _localizer["RetrievedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("GetAllRoles operation was cancelled");
                return RequestResponse<IEnumerable<IdentityRole>>.Fail("Operation was cancelled");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving all roles");
                return RequestResponse<IEnumerable<IdentityRole>>.InternalServerError(_localizer["SystemError"]);
            }
        }

        public async Task<RequestResponse<PagedResult<IdentityRole>>> GetAllRolesAsync(
            RoleQueryParameters queryParams, CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                //var validationResult = await _validationService.ValidateAsync(queryParams);
                //if (!validationResult.IsValid)
                //{
                //    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                //    _logger.LogWarning("GetAllRoles: Invalid query parameters - {Errors}", string.Join(", ", errors));
                //    return RequestResponse<PagedResult<IdentityRole>>.BadRequest(
                //        _localizer["InvalidQueryParameters"], errors);
                //}

                var query = _roleManager.Roles.AsQueryable();

                // تطبيق الفلاتر
                query = ApplyRoleFilters(query, queryParams);

                // تطبيق الترتيب
                query = ApplyRoleSorting(query, queryParams.SortBy, queryParams.SortOrder);

                var totalCount = await query.CountAsync(cancellationToken);

                var roles = await query
                    .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                    .Take(queryParams.PageSize)
                    .ToListAsync(cancellationToken);

                var result = new PagedResult<IdentityRole>
                {
                    Items = roles,
                    TotalCount = totalCount,
                    PageNumber = queryParams.PageNumber,
                    PageSize = queryParams.PageSize
                };

                _logger.LogInformation("GetAllRoles: Retrieved {Count} of {Total} roles", roles.Count, totalCount);
                return RequestResponse<PagedResult<IdentityRole>>.Ok(
                    result,
                    _localizer["Roles.RetrievedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("GetAllRoles: Operation was cancelled");
                return RequestResponse<PagedResult<IdentityRole>>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllRoles: Error retrieving roles");
                return RequestResponse<PagedResult<IdentityRole>>.InternalServerError(_localizer["SystemError"]);
            }
        }
        // دالة تطبيق الفلاتر
        private IQueryable<IdentityRole> ApplyRoleFilters(IQueryable<IdentityRole> query, RoleQueryParameters parameters)
        {
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(r =>
                    r.Name.Contains(parameters.SearchTerm) ||
                    r.NormalizedName.Contains(parameters.SearchTerm) ||
                    r.Id == parameters.roleId);
            }

            if (!string.IsNullOrWhiteSpace(parameters.Name))
            {
                query = query.Where(r => r.Name.Contains(parameters.Name));
            }

            // تم إزالة HasPermissions filter لأنه يصعب تطبيقه مع الـ Claims بدون تحميلها

            return query;
        }

        // دالة تطبيق الترتيب
        private IQueryable<IdentityRole> ApplyRoleSorting(IQueryable<IdentityRole> query, string sortBy, string sortOrder)
        {
            var isDescending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

            return (sortBy?.ToLower(), isDescending) switch
            {
                ("name", false) => query.OrderBy(r => r.Name),
                ("name", true) => query.OrderByDescending(r => r.Name),
                (_, _) => query.OrderBy(r => r.Name) // الترتيب الافتراضي
            };
        }

        public async Task<RequestResponse<bool>> AssignRoleToUserAsync(
           AssignRole2UserDTO request,
           CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                //var validationResult = await _validationService.ValidateAsync(request, cancellationToken);
                //if (!validationResult.IsValid)
                //{
                //    return RequestResponse<bool>.BadRequest(
                //        errors: validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                //    );
                //}

                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null || !user.IsActive)
                {
                    _logger.LogWarning(_localizer["UserNotFound"], request.UserId);
                    return RequestResponse<bool>.NotFound(_localizer["UserNotFound"]);
                }

                var validRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync(cancellationToken);
                if (!validRoles.Contains(request.RoleName))
                {
                    _logger.LogWarning(_localizer["RoleNotFound"], request.RoleName);
                    return RequestResponse<bool>.NotFound(_localizer["RoleNotFound"]);
                }

                cancellationToken.ThrowIfCancellationRequested();

                if (await _userManager.IsInRoleAsync(user, request.RoleName))
                {
                    _logger.LogWarning(_localizer["UserAlreadyHasRole"], request.UserId, request.RoleName);
                    return RequestResponse<bool>.BadRequest(_localizer["UserAlreadyHasRole"]);
                }

                var result = await _userManager.AddToRoleAsync(user, request.RoleName);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    _logger.LogWarning(_localizer["AssignRoleFailed"],
                        request.RoleName, request.UserId, string.Join(", ", errors));
                    return RequestResponse<bool>.Fail("", errors);
                }

                _logger.LogInformation(_localizer["AssignedSuccessfully"],
                    request.RoleName, request.UserId);
                return RequestResponse<bool>.Ok(
                    data: true,
                    message: _localizer["AssignedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"], request?.UserId);
                return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["SystemError"],
                    request?.RoleName, request?.UserId);
                return RequestResponse<bool>.InternalServerError(_localizer["SystemError"]);
            }
        }


        // إنشاء دور جديد
        public async Task<RequestResponse<IdentityRole>> AddNewRoleAsync(
            AddRoleDTO request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                //var validationResult = await _validationService.ValidateAsync(request, cancellationToken);
                //if (!validationResult.IsValid)
                //{
                //    return RequestResponse<IdentityRole>.BadRequest(
                //        errors: validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                //    );
                //}

                cancellationToken.ThrowIfCancellationRequested();

                var role = new IdentityRole(request.RoleName);
                var result = await _roleManager.CreateAsync(role);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    _logger.LogWarning(_localizer["CreateRoleFailed"],
                        request.RoleName, string.Join(", ", errors));
                    return RequestResponse<IdentityRole>.Fail("", errors);
                }

                _logger.LogInformation(_localizer["CreatedSuccessfully"], request.RoleName);
                return RequestResponse<IdentityRole>.Ok(
                    data: role,
                    message: _localizer["CreatedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"], request?.RoleName);
                return RequestResponse<IdentityRole>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["SystemError"], request?.RoleName);
                return RequestResponse<IdentityRole>.InternalServerError(_localizer["SystemError"]);
            }
        }
      

        public async Task<RequestResponse<bool>> RemoveUserFromRoleAsync(
        RemoveRoleRequest request,
        CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                //var validationResult = await _validationService.ValidateAsync(request, cancellationToken);
                //if (!validationResult.IsValid)
                //{
                //    return RequestResponse<bool>.BadRequest(
                //        errors: validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                //    );
                //}

                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null || !user.IsActive)
                {
                    _logger.LogWarning(_localizer["UserNotFound"], request.UserId);
                    return RequestResponse<bool>.NotFound(_localizer["UserNotFound"]);
                }

                var validRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync(cancellationToken);
                if (!validRoles.Contains(request.RoleName))
                {
                    _logger.LogWarning(_localizer["RoleNotFound"], request.RoleName);
                    return RequestResponse<bool>.NotFound(_localizer["RoleNotFound"]);
                }

                cancellationToken.ThrowIfCancellationRequested();

                if (!await _userManager.IsInRoleAsync(user, request.RoleName))
                {
                    _logger.LogWarning(_localizer["UserDoesNotHaveRole"], request.UserId, request.RoleName);
                    return RequestResponse<bool>.BadRequest(_localizer["UserDoesNotHaveRole"]);
                }

                var result = await _userManager.RemoveFromRoleAsync(user, request.RoleName);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    _logger.LogWarning(_localizer["RemoveRoleFailed"],
                        request.RoleName, request.UserId, string.Join(", ", errors));
                    return RequestResponse<bool>.Fail("Fail", errors);
                }

                _logger.LogInformation(_localizer["RemovedSuccessfully"],
                    request.RoleName, request.UserId);
                return RequestResponse<bool>.Ok(
                    data: true,
                    message: _localizer["RemovedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"], request?.UserId);
                return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["SystemError"],
                    request?.RoleName, request?.UserId);
                return RequestResponse<bool>.InternalServerError(_localizer["SystemError"]);
            }
        }
        // الحصول على أدوار مستخدم
        public async Task<RequestResponse<IEnumerable<string>>> GetUserRolesAsync(
            string userId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (string.IsNullOrEmpty(userId))
                {
                    _logger.LogWarning(_localizer["UserIdRequired"]);
                    return RequestResponse<IEnumerable<string>>.BadRequest(_localizer["UserIdRequired"]);
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning(_localizer["UserNotFound"], userId);
                    return RequestResponse<IEnumerable<string>>.NotFound(_localizer["UserNotFound"]);
                }

                if (!user.IsActive)
                {
                    _logger.LogWarning(_localizer["UserInactive"], userId);
                    return RequestResponse<IEnumerable<string>>.BadRequest(_localizer["UserInactive"]);
                }

                cancellationToken.ThrowIfCancellationRequested();

                var roles = await _userManager.GetRolesAsync(user);

                _logger.LogInformation(_localizer["UserRolesRetrievedSuccessfully"], userId);
                return RequestResponse<IEnumerable<string>>.Ok(
                    data: roles,
                    message: _localizer["UserRolesRetrievedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"]);
                return RequestResponse<IEnumerable<string>>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["SystemError"]);
                return RequestResponse<IEnumerable<string>>.InternalServerError(_localizer["SystemError"]);
            }
        }
        public async Task<RequestResponse<bool>> IsRoleExistsAsync(
           string roleName,
           CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (string.IsNullOrWhiteSpace(roleName))
                {
                    _logger.LogWarning(_localizer["RoleNameRequired"]);
                    return RequestResponse<bool>.BadRequest(
                        _localizer["RoleNameRequired"]);
                }

                var exists = await _roleManager.RoleExistsAsync(roleName);

                _logger.LogInformation(_localizer["RoleExistenceChecked"], roleName, exists);
                return RequestResponse<bool>.Ok(
                    data: exists,
                    message: exists
                        ? _localizer["RoleExists"]
                        : _localizer["RoleDoesNotExist"]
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

        public async Task<RequestResponse<bool>> IsInRoleAsync(
          string userId,
          string roleName,
          CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(roleName))
                {
                    _logger.LogWarning(_localizer["UserIdOrRoleNameRequired"]);
                    return RequestResponse<bool>.BadRequest(_localizer["UserIdOrRoleNameRequired"]);
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || !user.IsActive)
                {
                    _logger.LogWarning(_localizer["UserNotFound"], userId);
                    return RequestResponse<bool>.NotFound(_localizer["UserNotFound"]);
                }

                var isInRole = await _userManager.IsInRoleAsync(user, roleName);

                _logger.LogInformation(_localizer["CheckUserRoleSuccess"], userId, roleName, isInRole);
                return RequestResponse<bool>.Ok(
                    data: isInRole,
                    message: isInRole
                        ? _localizer["UserInRole"]
                        : _localizer["UserNotInRole"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"], userId);
                return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["SystemError"], userId, roleName);
                return RequestResponse<bool>.InternalServerError(_localizer["SystemError"]);
            }
        }
        public async Task<RequestResponse<bool>> UpdateUserRolesAsync(
          UpdateUserRolesRequest request,
          CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                //var validationResult = await _validationService.ValidateAsync(request, cancellationToken);
                //if (!validationResult.IsValid)
                //{
                //    return RequestResponse<bool>.BadRequest(
                //        errors: validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                //    );
                //}

                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null || !user.IsActive)
                {
                    _logger.LogWarning(_localizer["UserNotFound"], request.UserId);
                    return RequestResponse<bool>.NotFound(_localizer["UserNotFound"]);
                }

                var validRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync(cancellationToken);
                var invalidRoles = request.RoleNames.Except(validRoles).ToList();

                if (invalidRoles.Any())
                {
                    _logger.LogWarning(_localizer["InvalidRolesProvided"],
                        string.Join(", ", invalidRoles));
                    return RequestResponse<bool>.BadRequest(
                        _localizer["InvalidRolesProvided"]
                    );
                }

                cancellationToken.ThrowIfCancellationRequested();

                var currentRoles = await _userManager.GetRolesAsync(user);

                var rolesToAdd = request.RoleNames.Except(currentRoles).ToList();
                var rolesToRemove = currentRoles.Except(request.RoleNames).ToList();

                if (!rolesToAdd.Any() && !rolesToRemove.Any())
                {
                    _logger.LogInformation(_localizer["NoChangesDetected"], request.UserId);
                    return RequestResponse<bool>.Ok(
                        data: true,
                        message: _localizer["NoChangesDetected"]
                    );
                }

                using var transaction = await _dbcontext.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    if (rolesToRemove.Any())
                    {
                        var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                        if (!removeResult.Succeeded)
                        {
                            var errors = removeResult.Errors.Select(e => e.Description).ToList();
                            _logger.LogWarning(_localizer["RemoveRolesFailed"],
                                request.UserId, string.Join(", ", rolesToRemove), string.Join(", ", errors));

                            await transaction.RollbackAsync(cancellationToken);
                            return RequestResponse<bool>.Fail(_localizer["RemoveRolesFailed"], errors);
                        }
                    }

                    if (rolesToAdd.Any())
                    {
                        var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
                        if (!addResult.Succeeded)
                        {
                            var errors = addResult.Errors.Select(e => e.Description).ToList();
                            _logger.LogWarning(_localizer["AddRolesFailed"],
                                request.UserId, string.Join(", ", rolesToAdd), string.Join(", ", errors));

                            await transaction.RollbackAsync(cancellationToken);
                            return RequestResponse<bool>.Fail(_localizer["AddRolesFailed"], errors);
                        }
                    }

                    await transaction.CommitAsync(cancellationToken);

                    _logger.LogInformation(_localizer["UserRolesUpdatedSuccessfully"],
                        request.UserId,
                        rolesToAdd.Count > 0 ? $"Added: {string.Join(", ", rolesToAdd)}" : "",
                        rolesToRemove.Count > 0 ? $"Removed: {string.Join(", ", rolesToRemove)}" : "");

                    return RequestResponse<bool>.Ok(
                        data: true,
                        message: _localizer["UserRolesUpdatedSuccessfully"]
                    );
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"], request?.UserId);
                return RequestResponse<bool>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["UpdateUserRolesFailed"],
                    request?.UserId);
                return RequestResponse<bool>.InternalServerError(_localizer["SystemError"]);
            }
        }
        public async Task<RequestResponse<IdentityRole>> EditRoleAsync(
      EditRoleRequest request,
      CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                //var validationResult = await _validationService.ValidateAsync(request, cancellationToken);
                //if (!validationResult.IsValid)
                //{
                //    return RequestResponse<IdentityRole>.BadRequest(
                //        errors: validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                //    );
                //}

                var role = await _roleManager.FindByIdAsync(request.RoleId);
                if (role == null)
                {
                    _logger.LogWarning(_localizer["Roles.RoleNotFound"], request.RoleId);
                    return RequestResponse<IdentityRole>.NotFound(_localizer["Roles.RoleNotFound"]);
                }
                var existingRoles = await _roleManager.Roles.Select(s => s.Name).ToListAsync(cancellationToken);

                if (existingRoles.Contains(request.NewRoleName) && request.NewRoleName != role.Name)
                {
                    _logger.LogWarning(_localizer["Roles.RoleAlreadyExists"], request.NewRoleName);
                    return RequestResponse<IdentityRole>.BadRequest(_localizer["Roles.RoleAlreadyExists"]);
                }

                cancellationToken.ThrowIfCancellationRequested();

                role.Name = request.NewRoleName;
                var result = await _roleManager.UpdateAsync(role);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    _logger.LogWarning(_localizer["Roles.UpdateRoleFailed"],
                        request.RoleId, string.Join(", ", errors));
                    return RequestResponse<IdentityRole>.Fail("Fail", errors);
                }


                _logger.LogInformation(_localizer["Roles.UpdatedSuccessfully"], request.RoleId);
                return RequestResponse<IdentityRole>.Ok(
                    data: role,
                    message: _localizer["Roles.UpdatedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(_localizer["OperationCancelled"], request?.RoleId);
                return RequestResponse<IdentityRole>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, _localizer["Roles.SystemError"], request?.RoleId);
                return RequestResponse<IdentityRole>.InternalServerError(_localizer["Roles.SystemError"]);
            }
        }
    }
}

