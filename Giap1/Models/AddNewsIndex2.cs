using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Giap1.Models
{
    public class AddNewsIndex2
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDIndex2 { get; set; }
        public string? Title1 { get; set; }
        public string? Description1 { get; set; }
        public string? Title2 { get; set; }
        public string? Description2 { get; set; }
        public string? Title3 { get; set; }
        public string? Description3 { get; set; }
        public bool? IsActive { get; set; }
    }
}
