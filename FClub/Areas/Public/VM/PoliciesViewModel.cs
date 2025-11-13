using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.FrontEnd;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Enums;

namespace FClub.Areas.Public.VM
{
    public class PoliciesViewModel
    {
        //public SectionDto? QualityPolicy { get; set; }
        //public SectionDto? PrivacyPolicy { get; set; }
        //public SectionDto? TermsAndConditions { get; set; }
        public ContactUsDto? ContactSection { get; set; }
        public TopBarInfoDto? TopBarInfo { get; set; }
        public SectionDto? CurrentSection { get; set; }

    }
}
