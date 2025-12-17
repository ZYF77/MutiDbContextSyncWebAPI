using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicPositioning
{
    public long Id { get; set; }

    /// <summary>
    /// 成品物料号
    /// </summary>
    public long ProductMaterialId { get; set; }

    /// <summary>
    /// 物料号
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 仓库ID
    /// </summary>
    public long? Whid { get; set; }

    /// <summary>
    /// 库位ID
    /// </summary>
    public long WhlocationId { get; set; }
}
