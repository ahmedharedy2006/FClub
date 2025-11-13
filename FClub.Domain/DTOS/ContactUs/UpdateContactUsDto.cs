using FClub.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.ContactUs
{

    public class UpdateContactUsDto
    {
        [LocalizedRequired("WebsiteNameArRequired")]
        [LocalizedStringLength(200, "WebsiteNameArLength")]
        public string WebsitNameAr { get; set; }

        [LocalizedRequired("WebsiteNameEnRequired")]
        [LocalizedStringLength(200, "WebsiteNameEnLength")]
        public string WebsitNameEn { get; set; }

        [LocalizedRequired("EmailRequired")]
        [LocalizedEmailAddress("EmailFormat")]
        [LocalizedStringLength(100, "EmailLength")]
        public string Email { get; set; }

        [LocalizedRequired("Phone1Required")]
        [LocalizedStringLength(20, "Phone1Length")]
        public string Phone1 { get; set; }

        [LocalizedStringLength(20, "Phone2Length")]
        public string? Phone2 { get; set; }

        [LocalizedRequired("AddressArRequired")]
        [LocalizedStringLength(500, "AddressArLength")]
        public string AddressAr { get; set; }

        [LocalizedRequired("AddressEnRequired")]
        [LocalizedStringLength(500, "AddressEnLength")]
        public string AddressEn { get; set; }

        [LocalizedStringLength(500, "KeywordsLength")]
        public string? Keywords { get; set; }

        [LocalizedStringLength(2000, "DescriptionArLength")]
        public string? DescriptionAr { get; set; }

        [LocalizedStringLength(2000, "DescriptionEnLength")]
        public string? DescriptionEn { get; set; }

        [LocalizedUrl("GoogleMapUrlFormat")]
        [LocalizedStringLength(500, "GoogleMapUrlLength")]
        public string? GoogleMapUrl { get; set; }

        [LocalizedUrl("FacebookUrlFormat")]
        [LocalizedStringLength(200, "FacebookUrlLength")]
        public string? FacebookUrl { get; set; }

        [LocalizedUrl("TwitterUrlFormat")]
        [LocalizedStringLength(200, "TwitterUrlLength")]
        public string? TwitterUrl { get; set; }

        [LocalizedUrl("InstagramUrlFormat")]
        [LocalizedStringLength(200, "InstagramUrlLength")]
        public string? InstagramUrl { get; set; }

        [LocalizedUrl("YoutubeUrlFormat")]
        [LocalizedStringLength(200, "YoutubeUrlLength")]
        public string? YoutubeUrl { get; set; }

        [LocalizedUrl("TikTokUrlFormat")]
        [LocalizedStringLength(200, "TikTokUrlLength")]
        public string? TikTokUrl { get; set; }

        [LocalizedUrl("LinkedInUrlFormat")]
        [LocalizedStringLength(200, "LinkedInUrlLength")]
        public string? LinkedInUrl { get; set; }

        [LocalizedStringLength(500, "WorkingHoursLength")]
        public string? WorkingHours { get; set; }

        [LocalizedStringLength(1000, "ExtraConnectionLength")]
        public string? ExtraConnection { get; set; }
    }
}
