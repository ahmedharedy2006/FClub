using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.Event;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.FrontEnd;
using FClub.Domain.Enums;

namespace FClub.Areas.Public.VM
{
    public class EventsViewModel
    {
        public PagedResultN<EventDto>? Events { get; set; }
        public EventType? EventType { get; set; }
        public EventSearchModel? SearchModel { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 9;
        public int TotalPages => Events?.TotalCount > 0 ? (int)Math.Ceiling(Events.TotalCount / (double)PageSize) : 0;

        // إضافة خصائص الـ Layout
        public TopBarInfoDto TopBarInfo { get; set; } = new TopBarInfoDto();
        public ContactUsDto ContactSection { get; set; } = new ContactUsDto();
    }

}
