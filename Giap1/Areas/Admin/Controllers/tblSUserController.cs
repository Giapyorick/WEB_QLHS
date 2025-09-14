using Giap1.Areas.User.Models;
using Giap1.Models;
using Giap1.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Giap1.Areas.User.Controllers
{
    [Area("Admin")]
    public class tblSUserController : Controller
    {
        private readonly DoAn1Context _context;

        public tblSUserController(DoAn1Context context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(tblSUser user)
        {
            if (user == null)
                return NotFound();

            var kiemtraStudent = await _context.TblSUsers
                .FirstOrDefaultAsync(u => u.StudentID == user.StudentID);
            var kiemtraNameStudent1 = await _context.TblSUsers
                .FirstOrDefaultAsync(u => u.SUserName == user.SUserName);

            if (kiemtraStudent != null)
            {
                ModelState.AddModelError("", "Mã sinh viên đã tồn tại 1 tài khoản.");
                return View(user);
            }
            if (kiemtraNameStudent1 != null)
            {
                ModelState.AddModelError("", "Tên đăng nhập đã tồn tại 1 tài khoản.");
                return View(user);
            }

            user.SPassword = Functions.MD5Password(user.SPassword);
            _context.TblSUsers.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("List", new { page = 1 });
        }

        [HttpGet]
        public async Task<IActionResult> List( string? searchNameu, int page = 1, int pageSize = 5)
        {
            var query = _context.TblSUsers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchNameu))
            {
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.SUserName) && s.SUserName.Contains(searchNameu)) ||
                    s.StudentID.ToString().Contains(searchNameu)
                );
            }

            int totalItems = await query.CountAsync();
            var students = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagesu = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPageu = page;

            return View(students);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int ID)
        {
            var item = await _context.TblSUsers.FindAsync(ID);
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(tblSUser user)
        {
            var item = await _context.TblSUsers
               .FirstOrDefaultAsync(u => u.SUser == user.SUser); 

            if (item != null)
            {
                item.SUserName = user.SUserName;
                item.SPassword = Functions.MD5Password(user.SPassword);
                item.SParentPhone = user.SParentPhone;
                item.StudentID = user.StudentID;
                item.IsActive = user.IsActive;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("List", new { page = 1 });

        }

        [HttpPost]
        public async Task<IActionResult> Delete(tblSUser user)
        {
            var item = await _context.TblSUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SUser == user.SUser);
            if (item != null)
            {
                _context.TblSUsers.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("List", new { page = 1 });
        }
    }
}
