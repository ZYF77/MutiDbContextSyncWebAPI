using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicWeldGroup
{
    public int HinterId { get; set; }

    public int HweldInformationId { get; set; }

    public long HitemId { get; set; }

    public string? Hposition { get; set; }

    public string? HlineDiameter { get; set; }

    public string? Hcolour { get; set; }

    public string? Hremark { get; set; }
}
