using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.Event;
using FClub.Domain.DTOS.FrontEnd;

namespace FClub.Areas.Public.VM
{
    public class EventDetailsViewModel
    {
        public EventDto Event { get; set; } = new EventDto();
        public EventDto? PreviousEvent { get; set; }
        public EventDto? NextEvent { get; set; }

        public List<EventDto> RelatedEvents { get; set; } = new List<EventDto>();

        // إضافة خصائص الـ Layout
        public TopBarInfoDto TopBarInfo { get; set; } = new TopBarInfoDto();
        public ContactUsDto ContactSection { get; set; } = new ContactUsDto();
    }
}
