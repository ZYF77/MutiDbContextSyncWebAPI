using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicProportion
{
    public long Id { get; set; }

    /// <summary>
    /// 物料类型
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// 配送周期尾数比例
    /// </summary>
    public long Proportion { get; set; }
}
