using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizePrdWarpplan
{
    public string Warpplanid { get; set; } = null!;

    public DateTime? Makedate { get; set; }

    public DateTime? Planwarpdate { get; set; }

    public string? Warpaxistypeid { get; set; }

    public double? Totalwarpnumber { get; set; }

    public double? Planedquantity { get; set; }

    public double? Planengrossquantity { get; set; }

    public string? Warpaxisflag { get; set; }

    public string? Warpway { get; set; }

    public string? Warpdeviceid { get; set; }

    public string? Outwarpfactory { get; set; }

    public double? Finishquantity { get; set; }

    public double? Existquantity { get; set; }

    public DateTime? Warpsheetsentdate { get; set; }

    public string? Warpsheetsentperson { get; set; }

    public string? Warpsheetsentflag { get; set; }

    public DateTime? Warpenddate { get; set; }

    public string? Warpendperson { get; set; }

    public string? Warpendflag { get; set; }

    public string? Weaveway { get; set; }

    public string? Weavedeviceid { get; set; }

    public string? Outweavefactory { get; set; }

    public DateTime? Weavedate { get; set; }

    public DateTime? Weavesheetsentdate { get; set; }

    public string? Weavesheetsentperson { get; set; }

    public string? Weavesheetsentflag { get; set; }

    public DateTime? Weaveenddate { get; set; }

    public string? Weaveendperson { get; set; }

    public string? Weaveendflag { get; set; }

    public string? Warpremark { get; set; }
}
