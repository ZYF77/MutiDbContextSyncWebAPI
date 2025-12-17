using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 地址信息
/// </summary>
public partial class BasicAddress
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 地址信息
    /// </summary>
    public string Address { get; set; } = null!;

    /// <summary>
    /// 卸货
    /// </summary>
    public string Place { get; set; } = null!;

    /// <summary>
    /// 卸货道口
    /// </summary>
    public string Crossing { get; set; } = null!;

    /// <summary>
    /// 联系人
    /// </summary>
    public long EmployeeId { get; set; }

    /// <summary>
    /// 联系方式
    /// </summary>
    public string ContactInfo { get; set; } = null!;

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
