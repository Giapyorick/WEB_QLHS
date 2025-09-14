using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Giap1.Controllers
{
    public class HomeController : Controller
    {
        DoAn1Context db = new DoAn1Context();
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var item = (from b in db.TblTeachers
                        where b.IsActive == true
                        orderby b.TeacherId
                        select b).Take(3).ToList();
            return View(item);
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Pricing() 
        {
            return View();
        }
        public IActionResult Events()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Tin()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
