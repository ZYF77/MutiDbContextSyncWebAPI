using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicWhchangeRoute
{
    public long Id { get; set; }

    public long FromCode { get; set; }

    public long ToCode { get; set; }

    /// <summary>
    /// 是否需要接收（01：不需要接收；02：需要接收）
    /// </summary>
    public string Flag { get; set; } = null!;

    public DateTime? Createdate { get; set; }

    public string? CreateUser { get; set; }
}
