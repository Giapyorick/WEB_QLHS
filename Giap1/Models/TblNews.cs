using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Giap1.Models
{
    [Table("tblNews")]
    public class TblNews
    {
        [Key]
        public int NewsID { get; set; }
        public string? Title { get; set; }
        public string? Contents { get; set; }
        public string? Category { get; set; }
        public string? ImgNews { get; set; }
        public bool? IsActive { get; set; }
        public string? Link { get; set; }
        public string? Author { get; set; }
        public DateTime? CreateDate { get; set; }
        public int PostOrder {  get; set; } 
        public int MenuID { get; set; }
    }
}
