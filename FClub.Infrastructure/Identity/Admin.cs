using FClub.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Identity
{
    public class Admin : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DOB { get; set; }
        public DateTime Createtime { get; set; }
        public DateTime? LastLoginDate {  get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool IsActive { get; set; } = true;
        //public ICollection<UserActivity> Activities { get; set; } = new List<UserActivity>();

        public GenderType Gender { get; set; } = GenderType.Unknown;
        public Admin()
        {
            Id= Guid.NewGuid().ToString();
            Createtime = DateTime.UtcNow;
        }
    }
}
