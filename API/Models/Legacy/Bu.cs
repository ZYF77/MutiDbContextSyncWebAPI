using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class Bu
{
    public string? 料号 { get; set; }

    public string? 版本 { get; set; }

    public decimal? 结存 { get; set; }

    public string? 仓库 { get; set; }
}
