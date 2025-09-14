namespace Giap1.Models
{
    public class AddNewNews
    {
        public int NewsID { get; set; }
        public string? Title { get; set; }
        public string? Contents { get; set; }
        public string? Category { get; set; }
        public string? ImgNews { get; set; }
        public bool? IsActive { get; set; }
        public string? Link { get; set; }
        public string? Author { get; set; }
        public DateTime? CreateDate { get; set; }
        public int PostOrder { get; set; }
        public int MenuID { get; set; }
    }
}
