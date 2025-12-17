using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 阶段类型表
/// </summary>
public partial class BasicBillTypeClassify
{
    public long Id { get; set; }

    /// <summary>
    /// 单据类型Id
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 类型编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 类型名称
    /// </summary>
    public string Name { get; set; } = null!;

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

    /// <summary>
    /// 是否装箱
    /// </summary>
    public long CheckPacking { get; set; }
}
