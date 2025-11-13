using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.FrontEnd;
using FClub.Domain.DTOS.Section;

namespace FClub.Areas.Public.VM
{
    public class NewsDetailsViewModel
    {
        public SectionDto CurrentNews { get; set; }
        public List<SectionDto> RelatedNews { get; set; }
        public ContactUsDto ContactSection { get; set; }
        public TopBarInfoDto TopBarInfo { get; set; }
    }
}
