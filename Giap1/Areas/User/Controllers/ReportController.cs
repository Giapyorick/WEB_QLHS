using Giap1.Areas.User.Models;
using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Giap1.Areas.User.Controllers
{
    [Area("User")]
    public class ReportController : Controller
    {
        private readonly DoAn1Context _context;
        public ReportController(DoAn1Context context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        private async Task LayAnh()
        {
            var studentID = HttpContext.Session.GetInt32("StudentID");
            var student = await _context.TblStudents.FirstOrDefaultAsync(s => s.StudentId == studentID);
            if (student != null)
            {
                ViewBag.ImgStudent = student.ImgStudent;
            }
            else
            {
                ViewBag.ImgStudent = "/assets/img/R.png";
            }
        }
        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            ViewBag.Student = HttpContext.Session.GetInt32("StudentID");
            var studentid = HttpContext.Session.GetInt32("StudentID");
            var report = await _context.TblReports.FindAsync(studentid);
            if (report == null)
            {
                return NotFound();
            }

            var grades = await _context.TblGrades
                                .Include(g => g.Subject) 
                                .Where(g => g.StudentId == studentid)
                                .ToListAsync();
            var student = await _context.TblStudents
                .FirstOrDefaultAsync(s => s.StudentId == studentid);
            var viewModel = new ReportGradesModel
            {
                Report = report,
                Grades = grades,
                Student = student
            };
            await LayAnh();
            return View(viewModel);
            
        }

    }
}
