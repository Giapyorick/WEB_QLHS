using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Giap1.Models
{
    [Table("tblIndex1")]
    public class TblIndex1
    {
        [Key]
        public int IDIndex1 { get; set; }
        public string? Title { get; set; }
        public string? Title2 { get; set; }
        public string? SubTitle { get; set; }
        public string? BigIMG { get; set; } 
        public string? InsTitle { get; set; }
        public string? SubInsTilte { get;set; }
        public string? Tick1 { get; set; }
        public string? Tick2 { get; set; }
        public string? Tick3 { get; set; }
        public string? InsIMG { get; set; }
        public bool? IsActive { get; set; }
    }
}
