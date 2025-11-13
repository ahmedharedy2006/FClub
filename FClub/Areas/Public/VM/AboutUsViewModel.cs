using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.FrontEnd;
using FClub.Domain.DTOS.Section;

namespace FClub.Areas.Public.VM
{
    // في FClub.Areas.Public.VM
    public class AboutUsViewModel
    {
        public SectionDto AboutUs { get; set; }
        public SectionDto StrategyGoals { get; set; }
        public SectionDto DirectorWord { get; set; }
        public ContactUsDto ContactSection { get; set; }
        public TopBarInfoDto TopBarInfo { get; set; }
    }
}
