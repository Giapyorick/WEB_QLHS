using System;
using System.Collections.Generic;

namespace Giap1.Models;

public partial class TblStudent
{
    public int StudentId { get; set; }

    public string? StudentName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? Addresss { get; set; }

    public string? ParentPhoneNumber { get; set; }

    public string? ImgStudent { get; set; }

    public int? ClassId { get; set; }

    public int? ParentId { get; set; }

    public virtual TblClass? Class { get; set; }

    public virtual TblParent? Parent { get; set; }

    public virtual ICollection<TblGrade> TblGrades { get; set; } = new List<TblGrade>();

    public virtual ICollection<TblProgress> TblProgresses { get; set; } = new List<TblProgress>();

    public virtual ICollection<TblReport> TblReports { get; set; } = new List<TblReport>();

}
