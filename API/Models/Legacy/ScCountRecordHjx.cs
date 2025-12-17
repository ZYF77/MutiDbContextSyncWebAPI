using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScCountRecordHjx
{
    public long HinterId { get; set; }

    public string? Hday { get; set; }

    public string? Hhour { get; set; }

    public string? Hminute { get; set; }

    public string? Hsecond { get; set; }

    public string? Hsplice { get; set; }

    public string? Hsequence { get; set; }

    public string? HerrorNo { get; set; }

    public string? HerrorText { get; set; }

    public string? Hmode { get; set; }

    public string? HcrossSection { get; set; }

    public string? Hwidth { get; set; }

    public string? Hpressure { get; set; }

    public string? Hamplitude { get; set; }

    public string? HparCurve { get; set; }

    public string? Henergy { get; set; }

    public string? HcompHeight { get; set; }

    public string? HcompHeightRef { get; set; }

    public string? HweldHeight { get; set; }

    public string? HweldHeightRef { get; set; }

    public string? HweldTime { get; set; }

    public string? HweldTimeRef { get; set; }

    public string? HweldMode { get; set; }

    public long? HbillId { get; set; }

    public long? HitemId { get; set; }

    public DateTime? HdateTime { get; set; }

    public long? HresourceId { get; set; }
}
