using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Giap1.Areas.User.Controllers
{
    [Area("User")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DoAn1Context _context;

        public HomeController(ILogger<HomeController> logger, DoAn1Context context)
        {
            _logger = logger;
            _context = context;
        }

        public void LayDL()
        {
            var studentid = HttpContext.Session.GetInt32("StudentID");
            ViewBag.studentID = HttpContext.Session.GetInt32("StudentID");
            if (studentid.HasValue)
            {
                var students = _context.TblSUsers
                    .Include(u => u.Student)
                    .Where(u => u.StudentID == studentid.Value)
                    .Select(p => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                    {
                        Value = p.StudentID.ToString(),
                        Text = p.Student.StudentName
                    })
                    .ToList();
                
                ViewBag.Students = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(students, "Value", "Text");

                var img = _context.TblStudents.FirstOrDefault(s => s.StudentId == studentid);
                    if (img != null)
                        {
                            ViewBag.ImgStudent = img.ImgStudent;
                        }
                    else
                        {
                            ViewBag.ImgStudent = "/assets/img/R.png";
                        }

                var studentName = _context.TblSUsers
                    .Include(u => u.Student)
                    .Where(u => u.StudentID == studentid.Value)
                    .Select(u => u.Student.StudentName)
                    .FirstOrDefault();

                ViewBag.StudentName = studentName;

            }
            else
            {
                ViewBag.Students = null;
                ViewBag.StudentName = "Không tìm thấy sinh viên.";
            }
        }
       /* private async Task LayAnh()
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
        }*/
        public IActionResult Index()
        {
            LayDL();
            
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}