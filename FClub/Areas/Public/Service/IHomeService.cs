using FClub.Areas.Public.VM;

namespace FClub.Areas.Public.Service
{
    public interface IHomeService
    {
        Task<HomeViewModell> GetHomeDataAsync();

    }
}
