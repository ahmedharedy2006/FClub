using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Roles.Permassion
{
    public class PermissionGroup
    {
        public string GroupName { get; set; }
        public List<PermissionItem> Permissions { get; set; } = new List<PermissionItem>();
    }
}
