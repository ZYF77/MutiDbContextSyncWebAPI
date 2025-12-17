using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 工作中心档案
/// </summary>
public partial class BasicWorkCenter
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工作中心编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 工作中心名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 部门ID
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// 产线对应仓库Id
    /// </summary>
    public long WareHouseId { get; set; }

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

    public long ProcId { get; set; }
}
