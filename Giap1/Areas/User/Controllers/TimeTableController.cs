using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Giap1.Areas.User.Controllers
{
    public class TimeTableController : Controller
    {
        private readonly DoAn1Context _context;
        public TimeTableController(DoAn1Context context)
        {
            _context = context;
        }
        public IActionResult Timetable()
        {
            var timetable = (from t in _context.TblTimeTables
                             join s in _context.TblSubjects on t.SubjectID equals s.SubjectId
                             join te in _context.TblTeachers on t.TeacherID equals te.TeacherId
                             select new TimetableViewModel
                             {
                                 DayOfWeek = t.DayOfWeek,
                                 TimeSlot = t.TimeSlot,
                                 SubjectName = s.SubjectName,
                                 TeacherName = te.TeacherName,
                                 Room = t.Room
                             }).ToList();

            return View(timetable);
        }
    }
}
