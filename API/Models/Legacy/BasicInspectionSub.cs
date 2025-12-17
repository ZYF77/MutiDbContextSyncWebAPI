using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicInspectionSub
{
    public int HinterId { get; set; }

    public int HmainId { get; set; }

    public long HtheTemplateMainId { get; set; }

    public long HtheTemplateSubId { get; set; }

    public long HinspectionItemId { get; set; }

    public string Hqty { get; set; } = null!;

    public string? Hremark { get; set; }
}
