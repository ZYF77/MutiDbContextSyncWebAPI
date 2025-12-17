using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScMoldTransfer
{
    public long Id { get; set; }

    /// <summary>
    /// 机台ID
    /// </summary>
    public long ResourceId { get; set; }

    /// <summary>
    /// 模具ID
    /// </summary>
    public long MoldInfoId { get; set; }

    /// <summary>
    /// 仓库ID
    /// </summary>
    public long WareHouseId { get; set; }

    /// <summary>
    /// 库位ID
    /// </summary>
    public long WareAreaId { get; set; }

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
