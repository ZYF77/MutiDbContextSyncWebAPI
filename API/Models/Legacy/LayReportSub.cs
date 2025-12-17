using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class LayReportSub
{
    public long Id { get; set; }

    public long ReportId { get; set; }

    public string ReportViewName { get; set; } = null!;

    public string ReportSql { get; set; } = null!;

    public int ReportGraphicType { get; set; }

    public int ReportWidth { get; set; }

    public int ReportHeight { get; set; }

    public string Xnames { get; set; } = null!;

    public string XbarNames { get; set; } = null!;

    public string Ynames { get; set; } = null!;

    public string YbarNames { get; set; } = null!;

    public string ReportTitle { get; set; } = null!;

    public int AutoRefreshFlag { get; set; }

    public int ReportSort { get; set; }

    public int PageNumber { get; set; }

    public string ReportTotal { get; set; } = null!;

    public long LinkToReportId { get; set; }
}
