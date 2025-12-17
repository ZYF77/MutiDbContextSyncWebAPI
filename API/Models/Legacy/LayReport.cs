using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class LayReport
{
    public long Id { get; set; }

    public string ReportName { get; set; } = null!;

    public int ReportType { get; set; }

    public long UpdateUserId { get; set; }

    public DateTime UpdateTime { get; set; }

    public int Status { get; set; }
}
