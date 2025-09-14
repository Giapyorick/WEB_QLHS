using Microsoft.AspNetCore.Mvc;
using Giap1.Areas.User.Models;
using Giap1.Models;
using Giap1.Utilities;
using Microsoft.EntityFrameworkCore;
using System.Web.WebPages.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Giap1.Areas.User.Controllers
{
    [Area("User")]
    public class UserLoginController : Controller
    {
        private readonly DoAn1Context _context;
        public UserLoginController(DoAn1Context context)
        {  
            _context = context; 
        }
        public IActionResult Index()
        {
            return View();
        }
        
        

        [HttpPost]
        public IActionResult Index(tblSUser user)
        {
            
            if (user == null) return NotFound();

            string pw = Functions.MD5Password(user.SPassword);

            var check = _context.TblSUsers
                .Where(u => u.SUserName == user.SUserName && u.SPassword == pw)
                .FirstOrDefault();

            if (check == null)
            {
                TempData["ErrorMessage"] = "Tên tài khoản và mật khẩu sai!";
                return RedirectToAction("Index", "UserLogin");
            }
            HttpContext.Session.SetInt32("SUserID", check.SUser);
            HttpContext.Session.SetString("SUserName", check.SUserName ?? string.Empty);
            HttpContext.Session.SetString("SPhone", check.SParentPhone ?? string.Empty);
            HttpContext.Session.SetInt32("StudentID", check.StudentID);
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("SUserID");
            HttpContext.Session.Remove("SUserName");
            HttpContext.Session.Remove("SPhone");

            return RedirectToAction("Index", "UserLogin");
        }
    }
}
