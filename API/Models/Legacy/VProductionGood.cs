using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VProductionGood
{
    public string 产线编码 { get; set; } = null!;

    public string 产线描述 { get; set; } = null!;

    public string 产品编码 { get; set; } = null!;

    public string 产品描述 { get; set; } = null!;

    public string 工序编码 { get; set; } = null!;

    public string 工序描述 { get; set; } = null!;

    public decimal? 合格数 { get; set; }

    public decimal? 不良数 { get; set; }

    public decimal? 合格率 { get; set; }
}
