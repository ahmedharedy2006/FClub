using FClub.Application.Common;
using FClub.Domain.DTOS.Roles;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    public interface IRoleService
    {
        Task<RequestResponse<IdentityRole>> GetRoleByIdAsync(string roleId, CancellationToken cancellationToken = default);

        Task<RequestResponse<bool>> DeleteRoleAsync(string roleId, CancellationToken cancellationToken = default);

        Task<RequestResponse<IEnumerable<IdentityRole>>> GetAllRolesAsync(CancellationToken cancellationToken = default);

        Task<RequestResponse<PagedResult<IdentityRole>>> GetAllRolesAsync(RoleQueryParameters queryParams, CancellationToken cancellationToken = default);

        Task<RequestResponse<bool>> AssignRoleToUserAsync(AssignRole2UserDTO request, CancellationToken cancellationToken = default);

        Task<RequestResponse<IdentityRole>> AddNewRoleAsync(AddRoleDTO request, CancellationToken cancellationToken = default);

        Task<RequestResponse<bool>> RemoveUserFromRoleAsync(RemoveRoleRequest request, CancellationToken cancellationToken = default);

        Task<RequestResponse<IEnumerable<string>>> GetUserRolesAsync(string userId, CancellationToken cancellationToken = default);

        Task<RequestResponse<bool>> IsRoleExistsAsync(string roleName, CancellationToken cancellationToken = default);

        Task<RequestResponse<bool>> IsInRoleAsync(string userId, string roleName, CancellationToken cancellationToken = default);

        Task<RequestResponse<bool>> UpdateUserRolesAsync(UpdateUserRolesRequest request, CancellationToken cancellationToken = default);
        Task<RequestResponse<IdentityRole>> EditRoleAsync(EditRoleRequest request,CancellationToken cancellationToken = default);
    }
}
