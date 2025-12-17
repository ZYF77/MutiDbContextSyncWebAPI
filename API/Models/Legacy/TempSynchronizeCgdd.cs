using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizeCgdd
{
    public DateTime? Makedate { get; set; }

    public string Buyshid { get; set; } = null!;

    public string? Venderid { get; set; }

    public string? Sheetmaker { get; set; }

    public string? Sheetsentflag { get; set; }

    public DateTime? Sheetsentdate { get; set; }

    public string? Sheetsender { get; set; }

    public string? Finishflag { get; set; }

    public DateTime? Finishdate { get; set; }

    public string? Finishperson { get; set; }

    public string? Remark { get; set; }

    public string? Auditflag { get; set; }

    public string? Auditor { get; set; }

    public DateTime? Auditdate { get; set; }

    public string Mtrid { get; set; } = null!;

    public double Orderqty { get; set; }

    public double? Price { get; set; }

    public string? Orderid { get; set; }

    public double? Completeqty { get; set; }

    public string? Subremark { get; set; }

    public DateTime? Shipdate { get; set; }

    public string? Subfinishflag { get; set; }

    public DateTime? Subfinishdate { get; set; }

    public string? Subfinishperson { get; set; }

    public double? Chgqty { get; set; }
}
