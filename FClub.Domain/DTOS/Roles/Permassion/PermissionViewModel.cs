using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Roles.Permassion
{
    public class PermissionViewModel
    {
        public string Value { get; set; }
        public string DisplayName { get; set; }
        public bool IsSelected { get; set; }
    }
}
