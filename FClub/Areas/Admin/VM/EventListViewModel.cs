using FClub.Domain.DTOS.Event;

namespace FClub.Areas.Admin.VM
{
    public class EventListViewModel
    {
        public List<EventDto> Events { get; set; } = new List<EventDto>();
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public string? Filter { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
