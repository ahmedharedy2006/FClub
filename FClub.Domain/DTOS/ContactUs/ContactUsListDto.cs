using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.ContactUs
{
    public class ContactUsListDto
    {
        public int Id { get; set; }
        public string? WebsitNameAr { get; set; }
        public string? WebsitNameEn { get; set; }
        public string? Email { get; set; }
        public string? Phone1 { get; set; }
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
