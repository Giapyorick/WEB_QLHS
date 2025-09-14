using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.IO;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblTeacherController : Controller
    {
        private readonly DoAn1Context _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public tblTeacherController(DoAn1Context context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddNewTeacher ant)
        {
            if (ModelState.IsValid)
            {

                if (ant.formFile != null && ant.formFile.Length > 0)
                {
                    string Diachitep = Path.Combine(_webHostEnvironment.WebRootPath, "assets", "img", "Teachers");
                    if (!Directory.Exists(Diachitep))
                    {
                        Directory.CreateDirectory(Diachitep);
                    }
                    string tenAnh = $"Teacher_{Guid.NewGuid()}.jpg";
                    string diachiAnh = Path.Combine(Diachitep, tenAnh);
                    using (var stream = new FileStream(diachiAnh, FileMode.Create))
                    {
                        await ant.formFile.CopyToAsync(stream);
                    }
                    ant.ImgTeacher = $"assets/img/Teachers/{tenAnh}";
                }

                var item = new TblTeacher
                {
                    TeacherId = ant.TeacherId,
                    TeacherName = ant.TeacherName,
                    Sex = ant.Sex,
                    Position = ant.Position,
                    Email = ant.Email,
                    PhoneNumber = ant.PhoneNumber,
                    Descriptions = ant.Descriptions,
                    ImgTeacher = ant.ImgTeacher,
                    IsActive = ant.IsActive
                };
                await _context.TblTeachers.AddAsync(item);
                await _context.SaveChangesAsync();
                return RedirectToAction("List", new { page = 1 });
            }
            return View(ant);
        }


        [HttpGet]
        public async Task<IActionResult> List(string? searchNamet, int page = 1, int pageSize = 10)
        {
            var query = _context.TblTeachers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchNamet))
            {
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.TeacherName) && s.TeacherName.Contains(searchNamet)) ||
                    s.TeacherId.ToString().Contains(searchNamet) ||
                    (!string.IsNullOrEmpty(s.Position) && s.Position.Contains(searchNamet)) ||
                    (!string.IsNullOrEmpty(s.PhoneNumber) && s.PhoneNumber.Contains(searchNamet))
                );
            }
            int totalItems = await query.CountAsync();
            var students = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagest = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPaget = page;

            return View(students);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var items = await _context.TblTeachers.FindAsync(id);
            return View(items);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TblTeacher view)
        {
            var menu = await _context.TblTeachers.FindAsync(view.TeacherId);
            if (menu is not null)
            {
                menu.TeacherId = view.TeacherId;
                menu.TeacherName = view.TeacherName;
                menu.Sex = view.Sex;
                menu.Position = view.Position;
                menu.Email = view.Email;
                menu.PhoneNumber = view.PhoneNumber;
                menu.Descriptions = view.Descriptions;
                menu.ImgTeacher = view.ImgTeacher;
                menu.IsActive = view.IsActive;

                await _context.SaveChangesAsync();
            }
            return RedirectToAction("List", new { page = 1 });
        }
        [HttpPost]
        public async Task<IActionResult> Delete(TblTeacher view)
        {
            try
            {
                var menu = await _context.TblTeachers.AsNoTracking().FirstOrDefaultAsync(x => x.TeacherId == view.TeacherId);
                if (menu != null)
                {
                    if (!string.IsNullOrEmpty(menu.ImgTeacher))
                    {
                        string diachiAnh = Path.Combine(_webHostEnvironment.WebRootPath, menu.ImgTeacher.TrimStart('/'));
                        if (System.IO.File.Exists(diachiAnh))
                        {
                            System.IO.File.Delete(diachiAnh);
                        }
                    }
                    _context.TblTeachers.Remove(menu);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Xóa thông tin giáo viên thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không tìm thấy giáo viên.";
                }
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "Thông tin giáo viên đang được sử dụng nên không thể xóa.";
            }

            return RedirectToAction("List", new { page = 1 });
        }

        public async Task<IActionResult> ExportExcel()
        {
            List<TblTeacher> list;
            using (var context = new DoAn1Context())
            {
                list = await context.TblTeachers.ToListAsync();
            }

            var curentdate = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("TblStudent");

                worksheet.Cells["A1"].Value = "TeacherID";
                worksheet.Cells["B1"].Value = "TeacherName";
                worksheet.Cells["C1"].Value = "Gender";
                worksheet.Cells["D1"].Value = "Position";
                worksheet.Cells["E1"].Value = "Email";
                worksheet.Cells["F1"].Value = "Phone";
                worksheet.Cells["G1"].Value = "Image";

                for (int i = 0; i < list.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = list[i].TeacherId;
                    worksheet.Cells[i + 2, 2].Value = list[i].TeacherName;
                    worksheet.Cells[i + 2, 3].Value = list[i].Sex;
                    worksheet.Cells[i + 2, 4].Value = list[i].Position;
                    worksheet.Cells[i + 2, 5].Value = list[i].Email;
                    worksheet.Cells[i + 2, 6].Value = list[i].PhoneNumber;
                    worksheet.Cells[i + 2, 7].Value = list[i].ImgTeacher;
                }

                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream(await package.GetAsByteArrayAsync());
                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TblTeacher{curentdate}.xlsx");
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
                                var teachername = worksheet.Cells[row, 1].Value?.ToString();
                                var gender = worksheet.Cells[row, 2].Value?.ToString();
                                var position = worksheet.Cells[row, 3].Value?.ToString();
                                var email = worksheet.Cells[row, 4].Value?.ToString();
                                var phone = worksheet.Cells[row, 5].Value?.ToString();
                                var img = worksheet.Cells[row, 6].Value?.ToString();
                                if (!string.IsNullOrEmpty(teachername))
                                {
                                    var tblteacher = new TblTeacher
                                    {
                                        TeacherName = teachername,
                                        Sex = gender,
                                        Position = position,
                                        Email = email,
                                        PhoneNumber = phone,
                                        ImgTeacher = img,
                                    };

                                    context.TblTeachers.Add(tblteacher);
                                }
                                else
                                {
                                    TempData["Success"] = $"Bỏ qua dòng {row}: thiếu dữ liệu bắt buộc ở cột TeacherName.";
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
