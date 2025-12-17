using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class PProductionBarCodeTraceBack
{
    public string? 成品编码 { get; set; }

    public string? 成品名称 { get; set; }

    public string 条码 { get; set; } = null!;

    public string? 零件编码 { get; set; }

    public string? 零件名称 { get; set; }

    public string? 零件批次 { get; set; }

    public string? 扣料工序 { get; set; }

    public DateTime 扣料日期 { get; set; }
}
