using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicVResourceParam
{
    public long 产线id { get; set; }

    public string 产线编码 { get; set; } = null!;

    public string 产线描述 { get; set; } = null!;

    public string Plc { get; set; } = null!;

    public string Plc地址 { get; set; } = null!;

    public long 资源id { get; set; }

    public string 资源编码 { get; set; } = null!;

    public string 资源描述 { get; set; } = null!;

    public string 工序 { get; set; } = null!;

    public string 参数名 { get; set; } = null!;

    public string? 地址位 { get; set; }

    public string? 值 { get; set; }

    public DateTime? 更新时间 { get; set; }
}
