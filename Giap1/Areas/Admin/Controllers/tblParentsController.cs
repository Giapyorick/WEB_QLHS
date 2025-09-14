using Giap1.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblParentsController : Controller
    {
        private readonly DoAn1Context dbContext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public tblParentsController(DoAn1Context dbContext, IWebHostEnvironment webHostEnvironment)
        {
            this.dbContext = dbContext;
            this._webHostEnvironment = webHostEnvironment;   
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddNewParent anp)
        {
            if (ModelState.IsValid)
            {

                if (anp.formFile != null && anp.formFile.Length > 0)
                {
                    string Diachitep = Path.Combine(_webHostEnvironment.WebRootPath, "assets", "img", "Parents");
                    if (!Directory.Exists(Diachitep))
                    {
                        Directory.CreateDirectory(Diachitep);
                    }
                    string tenAnh = $"Parent_{Guid.NewGuid()}.jpg";
                    string diachiAnh = Path.Combine(Diachitep, tenAnh);
                    using (var stream = new FileStream(diachiAnh, FileMode.Create))
                    {
                        await anp.formFile.CopyToAsync(stream);
                    }
                    anp.ImgParent = $"assets/img/Parents/{tenAnh}";
                }
                var parent = new TblParent
                {
                    ParentId = anp.ParentId,
                    ParentName = anp.ParentName,
                    PhoneNumber = anp.PhoneNumber,
                    Email = anp.Email,
                    Addresss = anp.Addresss,
                    ImgParent = anp.ImgParent,
                };
                await dbContext.TblParents.AddAsync(parent);
                await dbContext.SaveChangesAsync();
                return RedirectToAction("List", new { page = 1 });
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> List( string? searchNamep, int page = 1, int pageSize = 5)
        {
            var query = dbContext.TblParents.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchNamep))
            {
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.ParentName) && s.ParentName.Contains(searchNamep)) ||
                    s.ParentId.ToString().Contains(searchNamep) ||
                    (!string.IsNullOrEmpty(s.Addresss) && s.Addresss.Contains(searchNamep)) ||
                    (!string.IsNullOrEmpty(s.PhoneNumber) && s.PhoneNumber.Contains(searchNamep))
                );
            }

            int totalItems = await query.CountAsync();
            var parent = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagesp = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPagep = page;
            return View(parent);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var items = await dbContext.TblParents.FindAsync(id);
            return View(items);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TblParent view)
        {
            var prt = await dbContext.TblParents.FindAsync(view.ParentId);
            if (prt is not null)
            {
                prt.ParentName = view.ParentName;
                prt.ParentId = view.ParentId;
                prt.PhoneNumber = view.PhoneNumber;
                prt.Email = view.Email;
                prt.Addresss = view.Addresss;
                prt.ImgParent = view.ImgParent;

                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("List", new { page = 1 });
        }
        [HttpPost]
        public async Task<IActionResult> Delete(TblParent view)
        {
            try
            {
                var prt = await dbContext.TblParents.AsNoTracking().FirstOrDefaultAsync(x => x.ParentId == view.ParentId);
                if (prt is not null)
                {
                    if (!string.IsNullOrEmpty(prt.ImgParent))
                    {
                        string diachiAnh = Path.Combine(_webHostEnvironment.WebRootPath, prt.ImgParent.TrimStart('/'));
                        if (System.IO.File.Exists(diachiAnh))
                        {
                            System.IO.File.Delete(diachiAnh);
                        }
                    }
                    dbContext.TblParents.Remove(prt);
                    await dbContext.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Xóa phụ huynh thành công";
                }
            }
            catch (DbUpdateException ex) 
            {
                TempData["ErrorMessage"] = "Không thể phụ huynh. Dữ liệu đang được sử dụng.";
            }
            return RedirectToAction("List", new { page = 1 });
        }
        public async Task<IActionResult> ExportExcel()
        {
            List<TblParent> list;
            using (var context = new DoAn1Context())
            {
                list = await context.TblParents.ToListAsync();
            }

            var curentdate = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("TblParents");

                worksheet.Cells["A1"].Value = "ParentID";
                worksheet.Cells["B1"].Value = "ParentName";
                worksheet.Cells["C1"].Value = "PhoneNumber";
                worksheet.Cells["D1"].Value = "Email";
                worksheet.Cells["E1"].Value = "Address";
                worksheet.Cells["F1"].Value = "img";

                for (int i = 0; i < list.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = list[i].ParentId;
                    worksheet.Cells[i + 2, 2].Value = list[i].ParentName;
                    worksheet.Cells[i + 2, 3].Value = list[i].PhoneNumber;
                    worksheet.Cells[i + 2, 4].Value = list[i].Email;
                    worksheet.Cells[i + 2, 5].Value = list[i].Addresss;
                    worksheet.Cells[i + 2, 6].Value = list[i].ImgParent;
                }
                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream(await package.GetAsByteArrayAsync());
                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TblParents_{curentdate}.xlsx");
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
                                var parentsname = worksheet.Cells[row, 1].Value?.ToString();
                                var phone = worksheet.Cells[row, 2].Value?.ToString();
                                var email = worksheet.Cells[row, 3].Value?.ToString();
                                var addres = worksheet.Cells[row, 4].Value?.ToString();
                                var img = worksheet.Cells[row, 5].Value?.ToString();
                                if (!string.IsNullOrEmpty(parentsname))
                                {
                                    var tblparents = new TblParent
                                    {
                                        ParentName = parentsname,
                                        PhoneNumber = "0"+phone,
                                        Email = email,
                                        Addresss = addres,
                                        ImgParent = img,
                                    };

                                    context.TblParents.Add(tblparents);
                                }
                                else
                                {
                                    TempData["Success"] = $"Bỏ qua dòng {row}: thiếu dữ liệu bắt buộc ở cột ParentName.";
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
