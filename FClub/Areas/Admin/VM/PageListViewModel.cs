using FClub.Domain.DTOS.Section;

namespace FClub.Areas.Admin.VM
{
    public class PageListViewModel
    {
        public List<SectionDto> Items { get; set; } = new List<SectionDto>();
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public string? Filter { get; set; }
    }
}
