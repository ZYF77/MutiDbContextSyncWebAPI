using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VProductionBarcodeInfo2
{
    public string? 生产订单号 { get; set; }

    public string? 条码 { get; set; }

    public string? 成品条码 { get; set; }

    public string? 产线编码 { get; set; }

    public string? 产线描述 { get; set; }

    public string? 设备编码 { get; set; }

    public string? 设备名称 { get; set; }

    public string? 工序编码 { get; set; }

    public string? 工序 { get; set; }

    public string? 检验项目 { get; set; }

    public string? 参数值 { get; set; }

    public DateTime? 操作时间 { get; set; }
}
