using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Roles
{
    public class UpdateUserRolesRequest
    {
        public string UserId { get; set; }

      
        public List<string> RoleNames { get; set; } = new List<string>();
    }
}
