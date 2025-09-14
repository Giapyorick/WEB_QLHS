using Giap1.Areas.Admin.Models;
using Giap1.Models;
using Giap1.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginAdminController : Controller
    {
        private readonly DoAn1Context _context;
        public LoginAdminController(DoAn1Context context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(tblAdminUser user)
        {
            if (user == null) return NotFound();

            string pw = Functions.MD5Password(user.Password);

            var check = _context.TblAdminUsers
                .Where(u => u.UserName == user.UserName && u.Password == pw)
                .FirstOrDefault();

            if (check == null)
            {
                TempData["ErrorMessage"] = "Tài khoản hoặc mật khẩu sai!";
                return RedirectToAction("Index", "LoginAdmin");
            }
            HttpContext.Session.SetInt32("UserID", check.UserID);
            HttpContext.Session.SetString("UserName", check.UserName ?? string.Empty);
            HttpContext.Session.SetString("Email", check.Email ?? string.Empty);
            HttpContext.Session.SetString("Role", check.Role ?? string.Empty);
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "LoginAdmin");
        }
    }

}
