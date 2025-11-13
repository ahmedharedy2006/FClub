using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.ContactUs
{
    public class CreateContactUsDto
    {
        [Required(ErrorMessage = "Website name in Arabic is required")]
        [StringLength(200, ErrorMessage = "Website name in Arabic cannot exceed 200 characters")]
        public string WebsitNameAr { get; set; } = string.Empty;

        [Required(ErrorMessage = "Website name in English is required")]
        [StringLength(200, ErrorMessage = "Website name in English cannot exceed 200 characters")]
        public string WebsitNameEn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone 1 is required")]
        [StringLength(20, ErrorMessage = "Phone 1 cannot exceed 20 characters")]
        public string Phone1 { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone 2 cannot exceed 20 characters")]
        public string? Phone2 { get; set; }

        [Required(ErrorMessage = "Address in Arabic is required")]
        [StringLength(500, ErrorMessage = "Address in Arabic cannot exceed 500 characters")]
        public string AddressAr { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address in English is required")]
        [StringLength(500, ErrorMessage = "Address in English cannot exceed 500 characters")]
        public string AddressEn { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Keywords cannot exceed 500 characters")]
        public string? Keywords { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string Description { get; set; } = string.Empty;

        [Url(ErrorMessage = "Invalid Google Map URL format")]
        [StringLength(500, ErrorMessage = "Google Map URL cannot exceed 500 characters")]
        public string? GoogleMapUrl { get; set; }

        [Url(ErrorMessage = "Invalid Facebook URL format")]
        [StringLength(200, ErrorMessage = "Facebook URL cannot exceed 200 characters")]
        public string? FacebookUrl { get; set; }

        [Url(ErrorMessage = "Invalid Twitter URL format")]
        [StringLength(200, ErrorMessage = "Twitter URL cannot exceed 200 characters")]
        public string? TwitterUrl { get; set; }

        [Url(ErrorMessage = "Invalid Instagram URL format")]
        [StringLength(200, ErrorMessage = "Instagram URL cannot exceed 200 characters")]
        public string? InstagramUrl { get; set; }

        [Url(ErrorMessage = "Invalid YouTube URL format")]
        [StringLength(200, ErrorMessage = "YouTube URL cannot exceed 200 characters")]
        public string? YoutubeUrl { get; set; }

        [Url(ErrorMessage = "Invalid TikTok URL format")]
        [StringLength(200, ErrorMessage = "TikTok URL cannot exceed 200 characters")]
        public string? TikTokUrl { get; set; }

        [Url(ErrorMessage = "Invalid LinkedIn URL format")]
        [StringLength(200, ErrorMessage = "LinkedIn URL cannot exceed 200 characters")]
        public string? LinkedInUrl { get; set; }

        [StringLength(500, ErrorMessage = "Working hours cannot exceed 500 characters")]
        public string? WorkingHours { get; set; }

        [StringLength(1000, ErrorMessage = "Extra connection cannot exceed 1000 characters")]
        public string? Extraconnaction { get; set; }
    }

}
