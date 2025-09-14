using System;
using System.Collections.Generic;

namespace Giap1.Models;

public partial class TblClass
{
    public int ClassId { get; set; }

    public string? ClassName { get; set; }

    public int? TeacherId { get; set; }

    public int Quantity { get; set; }

    public string? Term { get; set; }

    public virtual ICollection<TblStudent> TblStudents { get; set; } = new List<TblStudent>();

    public virtual TblTeacher? Teacher { get; set; }
}
