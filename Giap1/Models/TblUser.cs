using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Giap1.Models
{
    [Table("tblUser")]
    public class TblUser : IdentityUser
    {
        [Key]        
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? Passwork { get; set; }
        public int StudentID { get; set; }
    }
}
