using Giap1.Areas.Admin.Models;
using Giap1.Models;
using Giap1.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblAdminUserController : Controller
    {
        private readonly DoAn1Context _context;
        public tblAdminUserController(DoAn1Context context)
        {
            _context = context;
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task <IActionResult> Add(tblAdminUser user)
        {
            var kiemtraAdmin = await _context.TblAdminUsers.FirstOrDefaultAsync( s => s.UserName == user.UserName);
            if (kiemtraAdmin != null)
            {
                ModelState.AddModelError("", "Tên đăng nhập này đã tồn tại.");
                return View(user);
            }
            if (user == null) return NotFound();
            var check = _context.TblAdminUsers.Where(u => u.UserName == user.UserName).FirstOrDefault();
            user.Password = Functions.MD5Password(user.Password);
            _context.TblAdminUsers.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("List", new { page = 1 });
        }
        [HttpGet]
        public async Task< IActionResult> List(string? searchNamead, int page = 1, int pageSize = 5)
        {
            var query = _context.TblAdminUsers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchNamead))
            {
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.UserName) && s.UserName.Contains(searchNamead))
                );
            }

            int totalItems = await query.CountAsync();
            var students = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagesad = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPagead = page;

            return View(students);
        }

        [HttpGet]
        public async Task<IActionResult> Edit (int ID)
        {
            var item =  await _context.TblAdminUsers.FindAsync(ID);
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Edit (tblAdminUser user)
        {

            var item = await _context.TblAdminUsers
               .FirstOrDefaultAsync(u => u.UserID == user.UserID);
            if (item is not null)
            {
                item.UserID = user.UserID;
                item.UserName = user.UserName;
                item.Password = Functions.MD5Password(user.Password);
                item.Email = user.Email;
                item.IsActive = user.IsActive;
                item.Role = user.Role;

                await _context.SaveChangesAsync();
            }
            return RedirectToAction("List", new { page = 1 });
        }
        [HttpPost]
        public async Task<IActionResult> Delete (tblAdminUser user)
        {
            var item = await _context.TblAdminUsers.AsNoTracking().FirstOrDefaultAsync(s => s.UserID == user.UserID);
            if (item is not null)
            {
                _context.TblAdminUsers.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("List", new { page = 1 });

        }

    }
}
