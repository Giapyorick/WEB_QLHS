using System;
using System.Collections.Generic;

namespace Giap1.Models;

public partial class TblTeacher
{
    public int TeacherId { get; set; }

    public string? TeacherName { get; set; }

    public string? Sex { get; set; }

    public string? Position { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Descriptions { get; set; }

    public string? ImgTeacher { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<TblClass> TblClasses { get; set; } = new List<TblClass>();
}
