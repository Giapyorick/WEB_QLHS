using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Giap1.Areas.Admin.Models
{
    [Table("tblAdminMenu")]
    public class tblAdminMenu
    {
    [Key]
    public int AdminMenuID { get; set; }          
    public string? ItemMenu { get; set; }
    public int ItemLevel { get; set; }
    public int ParentLevel { get; set; }
    public int ItemOrder { get; set; }
    public bool IsActive { get; set; }
    public string? ItemTaget { get; set; }         
    public string? AreaName { get; set; }
    public string? ControllerName { get; set; }
    public string? ActionName { get; set; }
    public string? Icon { get; set; }
    public string? IdName { get; set; }
    public string? Role { get; set; }
} 
}