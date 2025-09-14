using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblGradesController : Controller
    {

        private readonly DoAn1Context dcontext;
        public tblGradesController(DoAn1Context context)
        {
            dcontext = context;
        }
        private void LayDL()
        {
            var subjectList = dcontext.TblSubjects
                    .Select(sj => new SelectListItem
                    {
                        Value = sj.SubjectId.ToString(),
                        Text = sj.SubjectName
                    }).ToList();
            var studentList = dcontext.TblStudents
                .Select(s => new SelectListItem
                {
                    Value = s.StudentId.ToString(),
                    Text = s.StudentName
                }).ToList();
            ViewBag.Students = new SelectList(studentList, "Value", "Text");
            ViewBag.Subject = new SelectList(subjectList, "Value", "Text");
        }
        private async Task LayAnh(int studentId)
        {
            var student = await dcontext.TblStudents.FirstOrDefaultAsync(s => s.StudentId == studentId);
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
        public async Task <IActionResult> Add(int id)  
        {
            var gradeModel = new AddNewGrade
            {
                StudentId = id  
            };
            await LayAnh(id);
            LayDL();
            return View(gradeModel);  
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddNewGrade anm)
        {
            var kiemtradiem = await dcontext.TblGrades
            .FirstOrDefaultAsync(g => g.StudentId == anm.StudentId && g.SubjectId == anm.SubjectId);

            if (kiemtradiem != null)
            {
                ModelState.AddModelError(string.Empty, "Điểm của môn này đã tồn tại!!!");

                LayDL();

                return View(anm); 
            }

            if (ModelState.IsValid)
            {
                var item = new TblGrade
                {
                    GradeId = anm.GradeId,
                    StudentId = anm.StudentId,
                    SubjectId = anm.SubjectId,
                    Grade = anm.Grade,
                    Term = anm.Term
                };

                await dcontext.TblGrades.AddAsync(item);
                await dcontext.SaveChangesAsync();
                return RedirectToAction("List", new { page = 1 });
            }

            LayDL();

            return View(anm);
        }
        [HttpGet]
        public async Task<IActionResult> List( string? searchSubject, string? searchStudent, int page = 1, int pageSize = 5)
        {
            LayDL();

            var query = dcontext.TblGrades.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchStudent))
            {
                query = query.Where(s =>
                    s.StudentId != null && s.StudentId.ToString().Contains(searchStudent)
                );
            }

            if (!string.IsNullOrWhiteSpace(searchSubject))
            {
                query = query.Where(s =>
                    s.SubjectId != null && s.SubjectId.ToString().Contains(searchSubject)
                );
            }

            int totalItems = await query.CountAsync();
            var students = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagesg = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPageg = page;
            ViewBag.PageSizeg = pageSize;
            ViewBag.SearchStudent = searchStudent;
            ViewBag.SearchSubject = searchSubject;

            return View(students);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var items = await dcontext.TblGrades.FindAsync(id);
            LayDL();
            return View(items);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TblGrade view)
        {
            if (!ModelState.IsValid)
            {
                LayDL();

                return View(view);
            }

            var menu = await dcontext.TblGrades.FindAsync(view.GradeId);
            var kiemtradiem = await dcontext.TblGrades
                .FirstOrDefaultAsync(g => g.StudentId == view.StudentId && g.SubjectId == view.SubjectId);

            if (kiemtradiem != null && kiemtradiem.GradeId != view.GradeId)
            {
                ModelState.AddModelError(string.Empty, "Điểm của môn này đã tồn tại!!!");

                LayDL();

                return View(view);
            }

            if (menu is not null)
            {
                menu.StudentId = view.StudentId;
                menu.SubjectId = view.SubjectId;
                menu.Grade = view.Grade;
                menu.Term = view.Term;
                await dcontext.SaveChangesAsync();
            }

            return RedirectToAction("List", new { page = 1 });
        }
        [HttpPost]
        public async Task<IActionResult> Delete(TblGrade view)
        {
            try
            {
                var menu = await dcontext.TblGrades.AsNoTracking().FirstOrDefaultAsync(x => x.GradeId == view.GradeId);
                if (menu is not null)
                {
                    dcontext.TblGrades.Remove(menu);
                    await dcontext.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Xóa điểm thành công!";
                }
            }
            catch (DbUpdateException ex)
            {
                TempData["ErrorMessage"] = "Không thể xóa điểm. Dữ liệu đang được sử dụng.";
            }
            return RedirectToAction("List", new { page = 1 });
        }
        public async Task<IActionResult> ExportExcel()
        {
            List<TblGrade> list;
            using (var context = new DoAn1Context())
            {
                list = await context.TblGrades.ToListAsync();
            }

            var curentdate = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("TblStudent");

                worksheet.Cells["A1"].Value = "GradeID";
                worksheet.Cells["B1"].Value = "StudentID";
                worksheet.Cells["C1"].Value = "SubjectID";
                worksheet.Cells["D1"].Value = "Grade";
                worksheet.Cells["E1"].Value = "Term";

                for (int i = 0; i < list.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = list[i].GradeId;
                    worksheet.Cells[i + 2, 2].Value = list[i].StudentId;
                    worksheet.Cells[i + 2, 3].Value = list[i].SubjectId;
                    worksheet.Cells[i + 2, 4].Value = list[i].Grade;
                    worksheet.Cells[i + 2, 5].Value = list[i].Term;
                }

                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream(await package.GetAsByteArrayAsync());
                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TblGrades{curentdate}.xlsx");
            }
        }
        [HttpGet]
        public IActionResult ViewImport()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ImportExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn một tệp Excel.";
                return RedirectToAction("ViewImport");
            }

            List<string> Thongbaoloi = new List<string>(); 

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        var rowCount = worksheet.Dimension.Rows;

                        using (var context = new DoAn1Context())
                        {
                            for (int row = 2; row <= rowCount; row++)
                            {
                                var studentid = worksheet.Cells[row, 1].Value?.ToString();
                                var subjectid = worksheet.Cells[row, 2].Value?.ToString();
                                var grade = worksheet.Cells[row, 3].Value?.ToString();
                                var term = worksheet.Cells[row, 4].Value?.ToString();

                                if (!string.IsNullOrEmpty(studentid) && !string.IsNullOrEmpty(subjectid))
                                {
                                    var Kiemtradiem = await context.TblGrades
                                        .FirstOrDefaultAsync(g => g.StudentId == int.Parse(studentid) && g.SubjectId == int.Parse(subjectid));

                                    if (Kiemtradiem != null)
                                    {
                                        Thongbaoloi.Add($"Dòng {row}: Điểm của học sinh với mã {studentid} và môn học với mã {subjectid} đã tồn tại.");
                                        continue;
                                    }

                                    var tblgrades = new TblGrade
                                    {
                                        StudentId = int.TryParse(studentid, out int student) ? student : 0,
                                        SubjectId = int.TryParse(subjectid, out int subject) ? subject : 0,
                                        Grade = float.TryParse(grade, out float grades) ? grades : 0f,
                                        Term = term
                                    };

                                    context.TblGrades.Add(tblgrades);
                                }
                                else
                                {
                                    Thongbaoloi.Add($"Dòng {row}: thiếu dữ liệu bắt buộc.");
                                }
                            }

                            if (Thongbaoloi.Count == 0)
                            {
                                try
                                {
                                    await context.SaveChangesAsync();
                                    TempData["SuccessMessage"] = "Import dữ liệu thành công!";
                                }
                                catch (Exception ex)
                                {
                                    TempData["ErrorMessage"] = "Có lỗi khi lưu dữ liệu: " + ex.InnerException?.Message ?? ex.Message;
                                }
                            }
                            else
                            {
                                TempData["ErrorMessage"] = string.Join("<br/>", Thongbaoloi);
                            }
                        }
                    }
                }
                return RedirectToAction("ViewImport");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("ViewImport");
            }
        }


    }
}