using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VTechnologyRoutingSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public string? 物料编码 { get; set; }

    public string? 物料名称 { get; set; }

    public int 序号 { get; set; }

    public string? 工序名称 { get; set; }

    public int? 工序类型 { get; set; }

    public long? 物料id { get; set; }
}
