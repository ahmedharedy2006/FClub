using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.FrontEnd;

namespace FClub.Areas.Public.VM
{
    public class LayoutViewModel
    {
        public TopBarInfoDto TopBarInfo { get; set; } = new TopBarInfoDto();
        public ContactUsDto ContactSection { get; set; } = new ContactUsDto();
    }
}
