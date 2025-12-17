using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicInspectionResult
{
    public int HinterId { get; set; }

    public int HsubId { get; set; }

    public long HfacilityId { get; set; }

    public long HtheTemplateMainId { get; set; }

    public long HtheTemplateSubId { get; set; }

    public long HinspectionItemId { get; set; }

    public string Hresult { get; set; } = null!;

    public DateTime Hdate { get; set; }

    public bool Hbit { get; set; }

    public string Hrecord { get; set; } = null!;

    public string Maker { get; set; } = null!;

    public string Checker { get; set; } = null!;

    public DateTime CheckDate { get; set; }

    public string CloseMan { get; set; } = null!;

    public DateTime CloseDate { get; set; }
}
