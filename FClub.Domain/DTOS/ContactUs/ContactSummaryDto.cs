using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.ContactUs
{
    public class ContactSummaryDto
    {
        public string? WebsitNameAr { get; set; }
        public string? WebsitNameEn { get; set; }
        public string? Email { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public string? AddressAr { get; set; }
        public string? AddressEn { get; set; }
        public string? WorkingHours { get; set; }
    }
}
