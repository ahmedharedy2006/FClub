using FClub.Domain.DTOS.Section;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.ContactUs
{
    public class ContactUsDto
    {
        public int Id { get; set; }
        public string? WebsitNameAr { get; set; }
        public string? WebsitNameEn { get; set; }
        public string? Email { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public string? AddressAr { get; set; }
        public string? AddressEn { get; set; }
        public string? Keywords { get; set; }
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }

        public string? GoogleMapUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? YoutubeUrl { get; set; }
        public string? TikTokUrl { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? WorkingHours { get; set; }
        public string? Extraconnaction { get; set; }

        // العلاقات
        //public ICollection<SectionDto> Sections { get; set; } = new List<SectionDto>();

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
