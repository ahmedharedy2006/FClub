using Microsoft.AspNetCore.Mvc;

namespace FClub.Areas.Admin.Controllers
{
    public class SectionsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
