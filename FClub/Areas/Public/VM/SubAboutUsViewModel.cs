using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.FrontEnd;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Enums;

namespace FClub.Areas.Public.VM
{
    public class SubAboutUsViewModel
    {
        public SectionDto AboutUs { get; set; }
        public SectionDto StrategyGoals { get; set; }
        public SectionDto DirectorWord { get; set; }
        public ContactUsDto ContactSection { get; set; }
        public TopBarInfoDto TopBarInfo { get; set; }
        public SectionType CurrentSection { get; set; } // لتحديد القسم الحالي
    }
}
