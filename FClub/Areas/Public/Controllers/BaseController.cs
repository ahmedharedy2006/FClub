using FClub.Areas.Public.Service;
using FClub.Areas.Public.VM;
using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Public.Controllers
{
    public class BaseController : Controller
    {
        private readonly ILayoutService _layoutService;

        public BaseController(ILayoutService layoutService)
        {
            _layoutService = layoutService;
        }

        protected async Task<LayoutViewModel> GetLayoutDataAsync()
        {
            return await _layoutService.GetLayoutDataAsync();
        }
    }
}
