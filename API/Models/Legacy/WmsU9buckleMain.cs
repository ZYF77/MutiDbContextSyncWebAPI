using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsU9buckleMain
{
    public long Id { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string U9billCode { get; set; } = null!;

    /// <summary>
    /// 供应商ID
    /// </summary>
    public DateTime U9billDate { get; set; }

    /// <summary>
    /// 客户
    /// </summary>
    public string SourceBillCode { get; set; } = null!;

    /// <summary>
    /// 产线
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// 优先号
    /// </summary>
    public long ErpId { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public int Status { get; set; }

    public string Remark { get; set; } = null!;

    /// <summary>
    /// 创建人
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
