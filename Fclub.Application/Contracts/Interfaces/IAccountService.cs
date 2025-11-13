using FClub.Application.Common;
using FClub.Domain.DTOS.User;
using FClub.Domain.DTOS.User.Request;
using FClub.Domain.DTOS.User.Response;
using FClub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    public interface IAccountService
    {
        //Task<IdentityResult> UpdateAsync(Admin user);
        //Task<IdentityResult> UpdateUserProfileAsync(EditProfileViewModel model, ClaimsPrincipal userPrincipal);
        //Task<Users> GetUserAsync(ClaimsPrincipal User);
        //List<Users> GetAllUsers();
        //Task<List<Users>> GetAllUsersAsync();
        //string GetDefaultProfilePictureUrl(string gender);
        //Task<IList<string>> GetRolesAsync(Admin user);
        //Task<IdentityResult> RemoveFromRoleAsync(Users user, string roleName);
        //Task<IdentityResult> AddToRoleAsync(Users user, string roleName);
        //Task<Users> FindByIdAsync(string userId);
        //Task<Users> GetUserByPhoneAsync(string phone);
        //Task<Users> FindByEmailAsync(string Email);
        //Task<IdentityResult> RegisterAsync(RegisterDto model, string returnUrl);
        Task<SignInResult> LoginAsync(string login, string password, bool rememberMe);
        Task<RequestResponse<string>> SignInAsync(LoginRequest request, CancellationToken cancellationToken = default);

        //Task<ExternalLoginInfo> GetExternalLoginInfoAsync();
        //Task<SignInResult> ExternalLoginSignInAsync(string provider, string providerKey, bool isPersistent, bool bypassTwoFactor);
        //Task<SignInResult> CreateUserAndLoginAsync(ExternalLoginConfirmationViewModel model, ExternalLoginInfo info);
        //AuthenticationProperties ConfigureExternalAuthenticationProperties(string provider, string redirectUrl);
        //Task<IdentityResult> ConfirmEmailAsync(string userId, string code);
        //Task<IdentityResult> UpdateExternalAuthenticationTokensAsync(ExternalLoginInfo info);
        //Task<string> GetReturnUrlAsync(string returnUrl);
        //Task<string> GeneratePasswordResetTokenAsync(Admin user);
        //Task<IdentityResult> ResetPasswordAsync(Admin user, string token, string newPassword);
        //Task SendResetPasswordEmailAsync(string email, string resetLink);
        Task<RequestResponse> SignOutAsync(CancellationToken cancellationToken = default);
        Task<RequestResponse<UserRegistrationResponse>> RegisterUser(RegisterRequest dto, CancellationToken cancellationToken = default);

    }
}
