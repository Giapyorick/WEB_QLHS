using System;
using System.Collections.Generic;

namespace Giap1.Models;

public partial class TblReport
{
    public int ReportId { get; set; }

    public int? StudentId { get; set; }

    public DateOnly? ReportDate { get; set; }

    public string? Content { get; set; }

    public string? Inspection {  get; set; }

    public virtual TblStudent? Student { get; set; }
}
