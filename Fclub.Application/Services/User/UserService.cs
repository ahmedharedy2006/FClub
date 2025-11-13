using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.Account;
using FClub.Domain.DTOS.User;
using FClub.Domain.Enums;
using FClub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FClub.Application.Services.User
{
    public class UserService: IUserService
    {
        private readonly UserManager<Admin> _userManager;
        private readonly SignInManager<Admin> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<AccountService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly IMapper _mapper;
        private const string DefaultRole = "User";

        public UserService(
          UserManager<Admin> userManager,
          SignInManager<Admin> signInManager,
          RoleManager<IdentityRole> roleManager,

          ICurrentUserService currentUserService,
          ILogger<AccountService> logger,
         IAppLocalizer localizer,
          IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;

            _currentUserService = currentUserService;
            _logger = logger;
            _localizer = localizer;
            _mapper = mapper;
        }
        public async Task<Admin?> FindUserAsync(string identifier, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(identifier))
            {
                _logger.LogWarning("FindUserAsync: Empty identifier provided");
                return null;
            }

            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                identifier = identifier.Trim();

                // البحث بالبريد الإلكتروني
                if (identifier.Contains("@"))
                {
                    var emailUser = await _userManager.FindByEmailAsync(identifier);
                    if (emailUser != null)
                    {
                        _logger.LogDebug("User found by email: {Identifier}", identifier);
                        return emailUser;
                    }
                }

                // البحث برقم الهاتف (مع تحسين الأداء)
                if (Regex.IsMatch(identifier, @"^\+?[\d\s\-]+$"))
                {
                    var normalizedPhone = Regex.Replace(identifier, @"[^\d]", "");
                    var phoneUser = await _userManager.Users
                        //.AsNoTracking()
                        .FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone,
                            cancellationToken);

                    if (phoneUser != null)
                    {
                        _logger.LogDebug("User found by phone: {Identifier}", identifier);
                        return phoneUser;
                    }
                }

                // البحث باسم المستخدم
                var usernameUser = await _userManager.FindByNameAsync(identifier.Trim());
                if (usernameUser != null)
                {
                    _logger.LogDebug("User found by username: {Identifier}", identifier);
                    return usernameUser;
                }

                _logger.LogInformation("User not found for identifier: {Identifier}", identifier);
                return null;
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("FindUserAsync operation was cancelled for identifier: {Identifier}", identifier);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error finding user for identifier: {Identifier}", identifier);
                throw; // أو return null حسب متطلباتك
            }
        }
        private async Task<bool> SetLastLoginDate(Admin user)
        {
            try
            {
                if (user == null) return false;

                user.LastLoginDate = DateTime.UtcNow;
                var result = await _userManager.UpdateAsync(user);
                return result.Succeeded;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting last login date for user {UserId}", user.Id);
                return false;
            }
        }
        private async Task<Dictionary<string, List<string>>> GetUserRolesBatchAsync(List<string> userIds)
        {
            var userRoles = new Dictionary<string, List<string>>();

            foreach (var userId in userIds)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    userRoles[userId] = roles.ToList();
                }
            }

            return userRoles;
        }
        public async Task<RequestResponse<PagedResult<UserResponse>>> GetAllUsersAsync(
  UserQueryParameters queryParams,
  CancellationToken cancellationToken = default)
        {
            try
            {
                // 1. التحقق من الإلغاء
                cancellationToken.ThrowIfCancellationRequested();

                //// 2. التحقق من صحة المدخلات
                //var validationResult = await _validationService.ValidateAsync(queryParams);
                //if (!validationResult.IsValid)
                //{
                //    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();

                //    _logger.LogWarning("GetAllUsers: Invalid query parameters - {Errors}",
                //        string.Join(", ", errors));
                //    return RequestResponse<PagedResult<UserResponse>>.BadRequest(
                //        _localizer["InvalidQueryParameters"], errors);
                //}

                // 3. بناء الاستعلام الأساسي مع التصفية المتقدمة
                var query = _userManager.Users.AsQueryable();

                query = ApplyFilters(query, queryParams);
                query = ApplySorting(query, queryParams.SortBy, queryParams.SortOrder);

                // 4. الحصول على العدد الكلي قبل التقسيم
                var totalCount = await query.CountAsync(cancellationToken);

                // 5. تطبيق التقسيم
                var users = await query
                    .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                    .Take(queryParams.PageSize)
                    .ToListAsync(cancellationToken);

                // 6. تحسين جلب الأدوار (Batch operation)
                var userRoles = await GetUserRolesBatchAsync(users.Select(u => u.Id).ToList());

                // 7. تعيين النتائج
                var userResponses = users.Select(user =>
                {
                    var response = _mapper.Map<UserResponse>(user);
                    response.Roles = userRoles.TryGetValue(user.Id, out var roles) ? roles : new List<string>();
                    return response;
                }).ToList();

                // 8. إنشاء النتيجة
                var result = new PagedResult<UserResponse>
                {
                    Items = userResponses,
                    TotalCount = totalCount,
                    PageNumber = queryParams.PageNumber,
                    PageSize = queryParams.PageSize
                };

                // 9. تسجيل النجاح
                _logger.LogInformation("Retrieved {Count} of {Total} users", userResponses.Count, totalCount);

                return RequestResponse<PagedResult<UserResponse>>.Ok(result, _localizer["UsersRetrievedSuccessfully"]);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Operation was cancelled");
                return RequestResponse<PagedResult<UserResponse>>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return RequestResponse<PagedResult<UserResponse>>.InternalServerError(_localizer["UnexpectedUsersError"]);
            }
        }
        private IQueryable<Admin> ApplySorting(IQueryable<Admin> query, string? sortBy, string? sortOrder)
        {
            sortOrder ??= "asc";
            sortBy ??= "UserName";

            return sortBy.ToLower() switch
            {
                "email" => sortOrder == "asc" ?
                    query.OrderBy(u => u.Email) :
                    query.OrderByDescending(u => u.Email),
                "firstname" => sortOrder == "asc" ?
                    query.OrderBy(u => u.FirstName) :
                    query.OrderByDescending(u => u.FirstName),
                "lastname" => sortOrder == "asc" ?
                    query.OrderBy(u => u.LastName) :
                    query.OrderByDescending(u => u.LastName),
                "createdat" => sortOrder == "asc" ?
                    query.OrderBy(u => u.Createtime) :
                    query.OrderByDescending(u => u.Createtime),
                "lastlogindate" => sortOrder == "asc" ?
                    query.OrderBy(u => u.LastLoginDate) :
                    query.OrderByDescending(u => u.LastLoginDate),
                _ => sortOrder == "asc" ?
                    query.OrderBy(u => u.UserName) :
                    query.OrderByDescending(u => u.UserName)
            };
        }

        // فئة معايير البحث

        // الدوال المساعدة
        private IQueryable<Admin> ApplyFilters(IQueryable<Admin> query, UserQueryParameters parameters)
        {
            if (query.Any())
            {
                if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
                {
                    var searchTerm = parameters.SearchTerm.Trim();
                    query = query.Where(u =>
                        u.UserName.ToLower().Contains(searchTerm.ToLower()) ||
                        u.Email.ToLower().Contains(searchTerm.ToLower()) ||
                        u.FirstName.ToLower().Contains(searchTerm.ToLower()) ||
                        u.LastName.ToLower().Contains(searchTerm.ToLower()) ||
                        u.PhoneNumber.Contains(searchTerm));
                }

                if (parameters.IsActive.HasValue)
                {
                    query = query.Where(u => u.IsActive == parameters.IsActive);
                }

                if (!string.IsNullOrEmpty(parameters.Email))
                {
                    query = query.Where(u => u.Email != null && u.Email.ToLower() == parameters.Email.ToLower().Trim());
                }



                if (parameters.CreatedFrom.HasValue || parameters.CreatedTo.HasValue)
                {
                    if (parameters.CreatedFrom.HasValue)
                    {
                        query = query.Where(u => u.Createtime >= parameters.CreatedFrom.Value);
                    }
                    if (parameters.CreatedTo.HasValue)
                    {
                        query = query.Where(u => u.Createtime <= parameters.CreatedTo.Value);
                    }
                }
            
                }
                else if (parameters.IsActive.HasValue) // للحفاظ على التوافق مع المعايير القديمة
                {
                    query = query.Where(u => u.IsActive == parameters.IsActive);
                }

            
                if (parameters.LastLoginFrom.HasValue || parameters.LastLoginTo.HasValue)
                {
                    if (parameters.LastLoginFrom.HasValue)
                    {
                        query = query.Where(u => u.LastLoginDate >= parameters.LastLoginFrom.Value);
                    }
                    if (parameters.LastLoginTo.HasValue)
                    {
                        query = query.Where(u => u.LastLoginDate <= parameters.LastLoginTo.Value);
                    }
                }

                return query;

        }

        public async Task<RequestResponse> SoftDeleteUserAsync(
string userId,
CancellationToken cancellationToken = default)
        {
            // 1. التحقق من صحة المدخلات
            if (string.IsNullOrWhiteSpace(userId))
            {
                _logger.LogWarning("DeleteUser: Attempted to delete user with empty ID");
                return RequestResponse.BadRequest(_localizer["UserCannotBeNull"]);
            }

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                // 2. البحث عن المستخدم
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("DeleteUser: User with ID {UserId} not found", userId);
                    return RequestResponse.NotFound(_localizer["UserNotFound"]);
                }

                // 3. تنفيذ الحذف الناعم (Soft Delete)
                user.IsActive = false;
                var updateResult = await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    var errors = updateResult.Errors
                        .Select(e => _localizer[e.Description].ToString())
                        .ToList();

                    _logger.LogError(
                        "DeleteUser: Failed to soft delete user {UserId}. Errors: {Errors}",
                        userId, string.Join(", ", errors));

                    return RequestResponse.Fail(
                        _localizer["SoftDeleteUserFailed"],
                        errors);
                }

                // 4. إرسال حدث الحذف (اختياري)
                //await PublishDeactivationEventAsync(user.Id, cancellationToken);

                _logger.LogInformation(
                    "DeleteUser: Successfully soft deleted (deactivated) user {UserId}",
                    userId);

                return RequestResponse.Ok(_localizer["UserDeactivatedSuccessfully"]);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("DeleteUser: Operation was cancelled for user {UserId}", userId);
                return RequestResponse.Fail(
                    _localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "DeleteUser: Unexpected error deactivating user {UserId}",
                    userId);

                return RequestResponse.InternalServerError(_localizer["UnexpectedError"]);
            }
        }
        public async Task<RequestResponse> RestorUserAsync(
string userId,
CancellationToken cancellationToken = default)
        {
            // 1. التحقق من صحة المدخلات
            if (string.IsNullOrWhiteSpace(userId))
            {
                _logger.LogWarning("DeleteUser: Attempted to delete user with empty ID");
                return RequestResponse.BadRequest(_localizer["UserCannotBeNull"]);
            }

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                // 2. البحث عن المستخدم
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("DeleteUser: User with ID {UserId} not found", userId);
                    return RequestResponse.NotFound(_localizer["UserNotFound"]);
                }

                // 3. تنفيذ الحذف الناعم (Soft Delete)
                user.IsActive = true;
                var updateResult = await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    var errors = updateResult.Errors
                        .Select(e => _localizer[e.Description].ToString())
                        .ToList();

                    _logger.LogError(
                        "DeleteUser: Failed to soft delete user {UserId}. Errors: {Errors}",
                        userId, string.Join(", ", errors));

                    return RequestResponse.Fail(
                        _localizer["SoftDeleteUserFailed"],
                        errors);
                }

                // 4. إرسال حدث الحذف (اختياري)
                //await PublishDeactivationEventAsync(user.Id, cancellationToken);

                _logger.LogInformation(
                    "DeleteUser: Successfully soft deleted (deactivated) user {UserId}",
                    userId);

                return RequestResponse.Ok(_localizer["UserDeactivatedSuccessfully"]);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("DeleteUser: Operation was cancelled for user {UserId}", userId);
                return RequestResponse.Fail(
                    _localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "DeleteUser: Unexpected error deactivating user {UserId}",
                    userId);

                return RequestResponse.InternalServerError(_localizer["UnexpectedError"]);
            }
        }
        public async Task<RequestResponse> RemoveUserAsync(
           string userId,
           CancellationToken cancellationToken = default)
        {
            // 1. التحقق من صحة المدخلات
            if (string.IsNullOrWhiteSpace(userId))
            {
                _logger.LogWarning("RemoveUser: Attempted to delete user with empty ID");
                return RequestResponse.BadRequest(_localizer["UserCannotBeNull"]);
            }

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                // 2. البحث عن المستخدم
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("RemoveUser: User with ID {UserId} not found", userId);
                    return RequestResponse.NotFound(_localizer["UserNotFound"]);
                }

                // 3. حذف المستخدم
                var deleteResult = await _userManager.DeleteAsync(user);
                if (!deleteResult.Succeeded)
                {
                    var errors = deleteResult.Errors
                        .Select(e => _localizer[e.Description].ToString())
                        .ToList();

                    _logger.LogError(
                        "RemoveUser: Failed to delete user {UserId}. Errors: {Errors}",
                        userId, string.Join(", ", errors));

                    return RequestResponse.Fail(
                        _localizer["DeleteUserFailed"],
                        errors);
                }

                // 4. إرسال حدث الحذف
                //await PublishDeletionEventAsync(user.Id, cancellationToken);

                _logger.LogInformation(
                    "RemoveUser: Successfully deleted user {UserId}",
                    userId);

                return RequestResponse.Ok(_localizer["UserDeletedSuccessfully"]);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("RemoveUser: Operation was cancelled for user {UserId}", userId);
                return RequestResponse.Fail(
                    _localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "RemoveUser: Unexpected error deleting user {UserId}",
                    userId);

                return RequestResponse.InternalServerError(_localizer["UnexpectedError"]);
            }
        }
        private static string MapGenderToString(GenderType gender)
        {
            return gender switch
            {
                GenderType.Male => "Male",
                GenderType.Female => "Female",
                GenderType.Other => "Other",
                GenderType.PreferNotToSay => "Prefer not to say",
                _ => "Unknown"
            };
        }
        public async Task<RequestResponse<UserResponse>> UpdateUserAsync(
      string userId,
      UpdateUserDTO request,
      CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                // 1. التحقق من صحة المدخلات
                if (string.IsNullOrWhiteSpace(userId))
                {
                    _logger.LogWarning("UpdateUser: Empty user ID provided");
                    return RequestResponse<UserResponse>.BadRequest(_localizer["UserIdRequired"]);
                }

                if (request is null)
                {
                    _logger.LogWarning("UpdateUser: Update request is null for user {UserId}", userId);
                    return RequestResponse<UserResponse>.BadRequest(_localizer["RequestCannotBeNull"]);
                }

                // 2. جلب المستخدم من قاعدة البيانات
                var user = await _userManager.FindByIdAsync(userId);
                if (user is null)
                {
                    _logger.LogWarning("UpdateUser: User with ID {UserId} not found", userId);
                    return RequestResponse<UserResponse>.NotFound(_localizer["UserNotFound"]);
                }
                cancellationToken.ThrowIfCancellationRequested();

                // 3. التحقق من وجود تغييرات فعلية (تم إلغاء التحقق من كلمة المرور)
                if (!HasUserChanges(request, user) && string.IsNullOrEmpty(request.NewPassword))
                {
                    _logger.LogInformation("UpdateUser: No changes detected for user {UserId}", userId);
                    return RequestResponse<UserResponse>.Error(
                        ResponseError.BadRequest,
                        _localizer["NoChangesDetected"]);
                }

                // 4. تطبيق التحديثات على البيانات الأساسية
                _mapper.Map(request, user);

                // 5. تغيير كلمة المرور إذا تم تقديم كلمة جديدة (بدون الحاجة لكلمة المرور الحالية)
                if (!string.IsNullOrWhiteSpace(request.NewPassword))
                {
                    // إعادة تعيين كلمة المرور مباشرة (لأنك الأدمن)
                    var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResult = await _userManager.ResetPasswordAsync(user, resetToken, request.NewPassword);

                    if (!passwordResult.Succeeded)
                    {
                        var errors = passwordResult.Errors
                            .Select(e => _localizer[e.Description].ToString())
                            .ToList();

                        _logger.LogError(
                            "UpdateUser: Failed to change password for user {UserId}. Errors: {Errors}",
                            userId, string.Join(", ", errors));

                        return RequestResponse<UserResponse>.Fail(
                            _localizer["PasswordChangeFailed"],
                            errors);
                    }
                }

                // 6. حفظ التغييرات الأخرى
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    var errors = updateResult.Errors
                        .Select(e => _localizer[e.Description].ToString())
                        .ToList();

                    _logger.LogError(
                        "UpdateUser: Failed to update user {UserId}. Errors: {Errors}",
                        userId, string.Join(", ", errors));

                    return RequestResponse<UserResponse>.Fail(
                        _localizer["UpdateFailed"],
                        errors);
                }
                cancellationToken.ThrowIfCancellationRequested();

                // 7. تحديث الدور إذا تم تقديمه
                if (!string.IsNullOrEmpty(request.SelectedRole))
                {
                    var currentRoles = await _userManager.GetRolesAsync(user);
                    if (currentRoles.Any())
                    {
                        await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    }
                    await _userManager.AddToRoleAsync(user, request.SelectedRole);
                }

                // 8. إعداد الاستجابة
                var userResponse = _mapper.Map<UserResponse>(user);
                _logger.LogInformation("UpdateUser: User {UserId} updated successfully by admin", userId);

                return RequestResponse<UserResponse>.Ok(
                    userResponse,
                    _localizer["UpdateSuccessful"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "UpdateUser: Unexpected error while updating user {UserId}",
                    userId);

                return RequestResponse<UserResponse>.Error(
                    ResponseError.InternalServerError,
                    _localizer["UpdateError"]);
            }
        }
        private bool HasUserChanges(UpdateUserDTO request, Admin user)
        {
            return !string.Equals(request.FirstName, user.FirstName, StringComparison.Ordinal) ||
                   !string.Equals(request.Email, user.Email, StringComparison.Ordinal) ||
                   !string.Equals(request.UserName, user.UserName, StringComparison.Ordinal);
             
        }
        public async Task<RequestResponse<UserResponse>> GetUserDetailsAsync(
    string userId,
    CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                // 1. التحقق من صحة المدخلات
                if (string.IsNullOrWhiteSpace(userId))
                {
                    _logger.LogWarning("GetUserDetails: Empty user ID provided");
                    return RequestResponse<UserResponse>.BadRequest(_localizer["UserIdRequired"]);
                }

                // 2. البحث عن المستخدم
                var user = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

                if (user == null)
                {
                    _logger.LogWarning("GetUserDetails: User with ID {UserId} not found", userId);
                    return RequestResponse<UserResponse>.NotFound(_localizer["UserNotFound"]);
                }

                // 3. جلب أدوار المستخدم
                var roles = await _userManager.GetRolesAsync(user);

                // 4. تعيين البيانات إلى نموذج الاستجابة
                var userDetails = _mapper.Map<UserResponse>(user);
                userDetails.Roles = roles.ToList();

                // 5. إضافة معلومات إضافية إذا لزم
                // userDetails.SomeAdditionalInfo = await GetAdditionalUserInfo(userId);

                _logger.LogDebug("GetUserDetails: Successfully retrieved details for user {UserId}", userId);

                return RequestResponse<UserResponse>.Ok(
                    userDetails,
                    _localizer["UserDetailsRetrievedSuccessfully"]);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("GetUserDetails: Operation was cancelled for user {UserId}", userId);
                return RequestResponse<UserResponse>.Fail(_localizer["OperationCancelled"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GetUserDetails: Unexpected error retrieving details for user {UserId}",
                    userId);

                return RequestResponse<UserResponse>.InternalServerError(_localizer["UnexpectedError"]);
            }
        }
    }
}
