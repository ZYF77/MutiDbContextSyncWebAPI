using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScControlInBillMain
{
    public long HinterId { get; set; }

    public string HbillNo { get; set; } = null!;

    public DateTime HbillDate { get; set; }

    public string Hreason { get; set; } = null!;

    public string Hmaker { get; set; } = null!;

    public string? Hremark { get; set; }

    public DateTime HmakeDate { get; set; }

    public int Hstatus { get; set; }

    public string? Hchecker { get; set; }

    public DateTime? HcheckDate { get; set; }

    public int? Hlogo { get; set; }

    public long? HitemDzid1 { get; set; }

    public long? HitemDzid2 { get; set; }
}
