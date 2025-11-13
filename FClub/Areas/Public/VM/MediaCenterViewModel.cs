using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.FrontEnd;

namespace FClub.Areas.Public.VM
{
    public class MediaCenterViewModel
    {
        public ContactUsDto? ContactSection { get; set; }
        public TopBarInfoDto? TopBarInfo { get; set; }
    }

}
