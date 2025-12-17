using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ClockInTime
{
    public int HinterId { get; set; }

    public string? IccardId { get; set; }

    public string? Hname { get; set; }

    public string? Hno { get; set; }

    public DateTime? HcheckInTime { get; set; }

    public DateTime? HcheckOutTime { get; set; }

    public DateOnly? Hdate { get; set; }

    public int? Hshifts { get; set; }

    public long? Hposition { get; set; }

    public int? Hstatus { get; set; }

    public int? Htype { get; set; }

    public int? HshiftId { get; set; }

    public long? WorkCenterId { get; set; }
}
