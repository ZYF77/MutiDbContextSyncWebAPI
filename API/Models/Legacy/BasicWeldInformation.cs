using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicWeldInformation
{
    public long HinterId { get; set; }

    public string HweldNum { get; set; } = null!;

    public string? HprojectNum { get; set; }

    public string? HcontrolNum { get; set; }

    public string? HweldNo { get; set; }

    public string? HterminalNum { get; set; }

    public string? Hcover { get; set; }

    public string? HweldingDrawing { get; set; }

    public DateTime? HupdateTime { get; set; }

    public string? Hprocess { get; set; }

    public string? HshrinkableParameter1 { get; set; }

    public string? HshrinkableParameter2 { get; set; }

    public string? HshrinkableProcess { get; set; }

    public string? HadhesiveParameter { get; set; }

    public string? HadhesiveProcess { get; set; }

    public string? Hremark { get; set; }
}
