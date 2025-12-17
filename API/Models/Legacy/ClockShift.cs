using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ClockShift
{
    public int HinterId { get; set; }

    public DateOnly Hdate { get; set; }

    public int Hshift { get; set; }

    public int Hstatus { get; set; }

    public long Hposition { get; set; }

    public DateTime? HshiftStrat { get; set; }

    public DateTime? HshiftEnd { get; set; }

    public string? HshiftStratMaker { get; set; }

    public string? HshiftEndMaker { get; set; }

    public DateTime? HstratMakerTime { get; set; }

    public DateTime? HendMakerTime { get; set; }

    public int? HplanNum { get; set; }

    public int Hjstatus { get; set; }

    public decimal Hahours { get; set; }

    public decimal Hrhours { get; set; }

    public decimal Hshours { get; set; }

    public decimal HprodectNum { get; set; }

    public decimal? HdownTime { get; set; }

    public int? Hpeople { get; set; }

    public long? WorkCenterId { get; set; }

    public decimal? Htarge { get; set; }
}
