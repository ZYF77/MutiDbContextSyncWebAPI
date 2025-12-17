using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VProductionOfflineRate
{
    public string 产线编码 { get; set; } = null!;

    public string 产线描述 { get; set; } = null!;

    public string 产品编码 { get; set; } = null!;

    public string 产品描述 { get; set; } = null!;

    public decimal? 上线数 { get; set; }

    public decimal? 下线数 { get; set; }

    public decimal? 下线率 { get; set; }

    public string? 日期 { get; set; }
}
