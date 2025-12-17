using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicProductIdTrolley
{
    public long Id { get; set; }

    /// <summary>
    /// 产品料号
    /// </summary>
    public long ProductId { get; set; }

    /// <summary>
    /// 台车规格
    /// </summary>
    public long Specs { get; set; }

    /// <summary>
    /// 每小时需求数量
    /// </summary>
    public string HourQty { get; set; } = null!;
}
