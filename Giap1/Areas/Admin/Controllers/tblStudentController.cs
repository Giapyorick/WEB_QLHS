using Giap1.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Web.WebPages;
using static System.Runtime.InteropServices.JavaScript.JSType;



namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblStudentController : Controller
    {
        private readonly DoAn1Context dbContext;
        private readonly IWebHostEnvironment _iwebHostEnvironment;
        public tblStudentController(DoAn1Context dbContext, IWebHostEnvironment iwebHostEnvironment)
        {
            this.dbContext = dbContext;
            _iwebHostEnvironment = iwebHostEnvironment;
        }
        public void LayDL()
        {
            var parents = dbContext.TblParents
            .Select(p => new SelectListItem
            {
                Value = p.ParentId.ToString(),
                Text = p.ParentName
            }).ToList();

            var classes = dbContext.TblClasses
            .Select(c => new SelectListItem
            {
                Value = c.ClassId.ToString(),
                Text = c.ClassName
            }).ToList();

            ViewBag.Classes = new SelectList(classes, "Value", "Text");
            ViewBag.Parents = new SelectList(parents, "Value", "Text");
        }

        [HttpGet]
        public IActionResult Add()
        {
            LayDL();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddNewStudent ans)
        {
            if (ModelState.IsValid)
            {
                if (ans.formFile != null && ans.formFile.Length > 0)
                {
                    string Diachitep = Path.Combine(_iwebHostEnvironment.WebRootPath, "assets", "img", "Students");
                    if (!Directory.Exists(Diachitep))
                    {
                        Directory.CreateDirectory(Diachitep);
                    }
                    string tenAnh = $"Students_{Guid.NewGuid()}.jpg";
                    string diachiAnh = Path.Combine(Diachitep, tenAnh);
                    using (var stream = new FileStream(diachiAnh, FileMode.Create))
                    {
                        await ans.formFile.CopyToAsync(stream);
                    }
                    ans.ImgStudent = $"assets/img/Students/{tenAnh}";
                }
                var student = new TblStudent
                {
                    StudentId = ans.StudentId,
                    StudentName = ans.StudentName,
                    DateOfBirth = ans.DateOfBirth,
                    Gender = ans.Gender,
                    Addresss = ans.Addresss,
                    ParentPhoneNumber = ans.ParentPhoneNumber,
                    ImgStudent = ans.ImgStudent,
                    ClassId = ans.ClassId,
                    ParentId = ans.ParentId,
                };
                await dbContext.TblStudents.AddAsync(student);
                await dbContext.SaveChangesAsync();
                return RedirectToAction("List", new { page = 1 });
            }
            LayDL();

            return View();
           
        }
        
        [HttpGet]
        public async Task<IActionResult> List(string? searchName, int page = 1, int pageSize = 5)
        {
            LayDL();
            var query = dbContext.TblStudents.AsQueryable();
            ViewBag.Role = HttpContext.Session.GetString("Role");
            if (!string.IsNullOrWhiteSpace(searchName))
            {
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.StudentName) && s.StudentName.Contains(searchName)) ||
                    s.StudentId.ToString().Contains(searchName) ||
                    (!string.IsNullOrEmpty(s.Addresss) && s.Addresss.Contains(searchName)) ||
                    (!string.IsNullOrEmpty(s.ParentPhoneNumber) && s.ParentPhoneNumber.Contains(searchName))
                );
            }

            int totalItems = await query.CountAsync();
            var students = await query
                .Skip((page - 1) * pageSize) 
                .Take(pageSize) 
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPage = page;

            return View(students);
        }



        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {

            var items = await dbContext.TblStudents.FindAsync(id);
            LayDL();
            
            return View(items);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TblStudent view)
        {
            var std = await dbContext.TblStudents.FindAsync(view.StudentId);
            if (std is not null)
            {
                std.StudentName = view.StudentName;
                std.StudentId = view.StudentId;
                std.DateOfBirth = view.DateOfBirth;
                std.Gender = view.Gender;
                std.Addresss = view.Addresss;
                std.ParentPhoneNumber = view.ParentPhoneNumber;
                std.ImgStudent = view.ImgStudent;
                std.ClassId = view.ClassId;
                std.ParentId = view.ParentId;

                await dbContext.SaveChangesAsync();
            }
            LayDL();
            return RedirectToAction("List", new { page = 1 });
        }
        [HttpPost]
        public async Task<IActionResult> Delete(TblStudent view)
        {
            try
            {
                var std = await dbContext.TblStudents.AsNoTracking().FirstOrDefaultAsync(x => x.StudentId == view.StudentId);
                if (std != null)
                {
                    if (!string.IsNullOrEmpty(std.ImgStudent))
                    {
                        string diachiAnh = Path.Combine(_iwebHostEnvironment.WebRootPath, std.ImgStudent.TrimStart('/'));
                        if (System.IO.File.Exists(diachiAnh))
                        {
                            System.IO.File.Delete(diachiAnh);
                        }
                    }
                    dbContext.TblStudents.Remove(std);
                    await dbContext.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Xóa học sinh thành công.";
                }
            }
            catch (DbUpdateException ex)
            {
                TempData["ErrorMessage"] = "Không thể xóa học sinh. Dữ liệu đang được sử dụng.";
            
            }
            return RedirectToAction("List", new { page = 1 });

        }
        
        public async Task<IActionResult> ExportExcel()
        {
            List<TblStudent> list;
            using (var context = new DoAn1Context())
            {
                list = await context.TblStudents.ToListAsync();
            }

            var curentdate = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("TblStudent");

                worksheet.Cells["A1"].Value = "StudentID";
                worksheet.Cells["B1"].Value = "StudentName";
                worksheet.Cells["C1"].Value = "DateofBỉth";
                worksheet.Cells["D1"].Value = "Gender";
                worksheet.Cells["E1"].Value = "Address";
                worksheet.Cells["F1"].Value = "ParentPhone";
                worksheet.Cells["G1"].Value = "Imgage";
                worksheet.Cells["H1"].Value = "ClassID";
                worksheet.Cells["I1"].Value = "ParentID";

                for (int i = 0; i < list.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = list[i].StudentId;
                    worksheet.Cells[i + 2, 2].Value = list[i].StudentName;
                    worksheet.Cells[i + 2, 3].Value = list[i].DateOfBirth.ToString();
                    worksheet.Cells[i + 2, 4].Value = list[i].Gender;
                    worksheet.Cells[i + 2, 5].Value = list[i].Addresss;
                    worksheet.Cells[i + 2, 6].Value = list[i].ParentPhoneNumber;
                    worksheet.Cells[i + 2, 7].Value = list[i].ImgStudent;
                    worksheet.Cells[i + 2, 8].Value = list[i].ClassId;
                    worksheet.Cells[i + 2, 9].Value = list[i].ParentId;
                }

                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream(await package.GetAsByteArrayAsync());
                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TblStudent_{curentdate}.xlsx");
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
                TempData["Error"] = "Vui lòng chọn một tệp Excel.";
                return RedirectToAction("ViewImport");
            }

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
                                var studentname = worksheet.Cells[row, 1].Value?.ToString();
                                var date = worksheet.Cells[row, 2].Value?.ToString();
                                var gender = worksheet.Cells[row, 3].Value?.ToString();
                                var addres = worksheet.Cells[row, 4].Value?.ToString();
                                var phone = worksheet.Cells[row, 5].Value?.ToString();
                                var img = worksheet.Cells[row, 6].Value?.ToString();
                                var classid = worksheet.Cells[row, 7].Value?.ToString();
                                var parentid = worksheet.Cells[row, 8].Value?.ToString();
                                var datePart = date.Substring(0, 10);
                                var currentdate = DateOnly.Parse(datePart);
                                if (!string.IsNullOrEmpty(studentname))
                                {
                                    var tblstudent = new TblStudent
                                    {
                                        StudentName = studentname,
                                        DateOfBirth = currentdate,
                                        Gender = gender,
                                        Addresss = addres,
                                        ParentPhoneNumber = phone,
                                        ImgStudent = img,
                                        ClassId = int.TryParse(classid, out int classs) ? classs : 0,
                                        ParentId = int.TryParse(parentid, out int parent) ? parent : 0,
                                    };

                                    context.TblStudents.Add(tblstudent);
                                }
                                else
                                {
                                    TempData["Success"] = $"Bỏ qua dòng {row}: thiếu dữ liệu bắt buộc.";
                                    return RedirectToAction("ViewImport");
                                }
                            }


                            try
                            {
                                await context.SaveChangesAsync();
                            }
                            catch (Exception ex)
                            {
                                TempData["Error"] = "Có lỗi khi lưu dữ liệu: " + ex.InnerException?.Message ?? ex.Message;
                                return RedirectToAction("ViewImport");
                            }

                        }
                    }
                }

                TempData["Success"] = "Import dữ liệu thành công!";
                return RedirectToAction("ViewImport");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("ViewImport");
            }
        }
    }
}
