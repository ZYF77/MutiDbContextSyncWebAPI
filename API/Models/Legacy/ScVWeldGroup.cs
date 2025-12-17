using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScVWeldGroup
{
    public int HinterId { get; set; }

    public int HweldInformationId { get; set; }

    public long? HitemId { get; set; }

    public string? Hposition { get; set; }

    public string? HlineDiameter { get; set; }

    public string? Hcolour { get; set; }

    public string? Hremark { get; set; }

    public string? HitemNumber { get; set; }

    public string? HreplaceFrontNumber { get; set; }
}
