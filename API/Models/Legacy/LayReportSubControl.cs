using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class LayReportSubControl
{
    public long Id { get; set; }

    public long ReportSubId { get; set; }

    public string ReportSubField { get; set; } = null!;

    public string ControlTitle { get; set; } = null!;

    public int ControlType { get; set; }

    public string ControlDataSource { get; set; } = null!;

    public string ControlDataTextField { get; set; } = null!;

    public string ControlDataValueField { get; set; } = null!;
}
