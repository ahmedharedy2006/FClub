using FClub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class ContactForm : BaseEntity
    {
        public string SenderName { get; set; }
        public string SenderEmail { get; set; }
        public string Subject { get; set; }
        public string Massage { get; set; }
        public DateTime SendTime { get; set; } = DateTime.UtcNow;
    }
}
