using Microsoft.AspNetCore.Mvc;

namespace Giap1.Areas.Admin.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
