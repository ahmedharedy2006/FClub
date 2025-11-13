using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.Section;

namespace FClub.Areas.Public.VM
{
    public class NewsPartialViewModel:LayoutViewModel
    {
        public PagedResultN<SectionDto> News { get; set; }= new PagedResultN<SectionDto>();
        public string? SearchTerm { get; set; }
        public int? SelectedYear { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int? Year {  get; set; }
        public List<int>? AvailableYears {  get; set; } = new List<int>();
    }
}
