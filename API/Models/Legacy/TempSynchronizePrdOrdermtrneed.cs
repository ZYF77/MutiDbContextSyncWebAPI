using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizePrdOrdermtrneed
{
    public DateTime Computedate { get; set; }

    public string Orderid { get; set; } = null!;

    public string Productid { get; set; } = null!;

    public double? Productquantity { get; set; }

    public string Mtrflag { get; set; } = null!;

    public string Materialid { get; set; } = null!;

    public double? Needmtrquantity { get; set; }

    public DateTime? Begindate { get; set; }

    public DateTime? Enddate { get; set; }

    public string? Auditflag { get; set; }

    public DateTime? Auditdate { get; set; }

    public string? Auditor { get; set; }

    public string? Processflag { get; set; }

    public DateTime? Processdate { get; set; }

    public string? Processperson { get; set; }

    public long Serialnum { get; set; }

    public int Timenum { get; set; }

    public string? Inputperson { get; set; }

    public string? Mtrneedremark { get; set; }
}
