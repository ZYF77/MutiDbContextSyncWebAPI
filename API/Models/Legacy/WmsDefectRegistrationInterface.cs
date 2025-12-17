using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsDefectRegistrationInterface
{
    public long Id { get; set; }

    public string? ProductionOrder { get; set; }

    public string? Roll { get; set; }

    public string? Grid { get; set; }

    public string? DefectCode { get; set; }

    public decimal? DefectStart { get; set; }

    public decimal? DefectEnd { get; set; }

    public string? DefectName { get; set; }

    public decimal? Severity { get; set; }

    public string? Describe { get; set; }

    public int? CountValue { get; set; }

    public int? IsDelete { get; set; }

    public int? IsReprocess { get; set; }

    public int? IsSuspend { get; set; }

    public int? IsUndefined { get; set; }

    public string Remark { get; set; } = null!;
}
