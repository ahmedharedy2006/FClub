using FClub.Domain.Common;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Identity
{
    public class UserActivity : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public Admin User { get; set; } = null!;
        public string Action { get; set; } = string.Empty; // مثل "Create", "Update", "Delete"
        public EntityType? Type { get; set; }  // مثل "Section", "Event"
        public int? EntityId { get; set; }
        public string? Details { get; set; }
        public string? IpAddress { get; set; }
    }
}
