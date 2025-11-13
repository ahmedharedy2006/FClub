using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Roles.Permassion
{
    public class RolePermissionsViewModel
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public List<string> SelectedPermissions { get; set; } = new();
        public List<PermissionViewModel> Permissions { get; set; } = new(); // تغيير من PermissionGroups إلى Permissions
    }
}
