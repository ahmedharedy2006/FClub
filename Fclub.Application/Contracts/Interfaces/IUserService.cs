using FClub.Application.Common;
using FClub.Domain.DTOS.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{

    public interface IUserService
    {
        Task<RequestResponse<PagedResult<UserResponse>>> GetAllUsersAsync(
            UserQueryParameters queryParams,
            CancellationToken cancellationToken = default);

        Task<RequestResponse> SoftDeleteUserAsync(
            string userId,
            CancellationToken cancellationToken = default);

        Task<RequestResponse> RestorUserAsync(
            string userId,
            CancellationToken cancellationToken = default);

        Task<RequestResponse> RemoveUserAsync(
            string userId,
            CancellationToken cancellationToken = default);

        Task<RequestResponse<UserResponse>> UpdateUserAsync(
            string userId,
            UpdateUserDTO request,
            CancellationToken cancellationToken = default);
        Task<RequestResponse<UserResponse>> GetUserDetailsAsync(
   string userId,
   CancellationToken cancellationToken = default);
    }
}
