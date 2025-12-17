using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ReportChangeMaterial
{
    public string 物料编码 { get; set; } = null!;

    public string 物料描述 { get; set; } = null!;

    public long? CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long Id { get; set; }

    public int Type { get; set; }

    public string? Date { get; set; }
}
