using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionParamValue
{
    public long Id { get; set; }

    public long Resourceid { get; set; }

    public long ResourceSubid { get; set; }

    public long Acquisitionid { get; set; }

    public string Hkey { get; set; } = null!;

    public string? Remark { get; set; }

    public string? ParamValue { get; set; }

    public DateTime? DateTime { get; set; }

    public string? BarCode { get; set; }

    public string? Status { get; set; }

    public long? ProcessId { get; set; }
}
