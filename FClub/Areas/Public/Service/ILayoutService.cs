using FClub.Areas.Public.VM;

namespace FClub.Areas.Public.Service
{
    public interface ILayoutService
    {
        Task<LayoutViewModel> GetLayoutDataAsync();
    }
}
