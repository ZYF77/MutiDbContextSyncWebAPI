using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicInspectionItem
{
    public long Id { get; set; }

    public string Content { get; set; } = null!;

    public string Methods { get; set; } = null!;

    public string Standard { get; set; } = null!;

    public string FacilityType { get; set; } = null!;

    public string DataType { get; set; } = null!;

    public decimal Qty { get; set; }

    public decimal Qty1 { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 停用标记(0启用,1停用)
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 创建人ID
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后修改人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }
}
