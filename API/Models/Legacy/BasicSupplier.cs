using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 供应商档案
/// </summary>
public partial class BasicSupplier
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 供应商编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 联系人
    /// </summary>
    public string Contacts { get; set; } = null!;

    /// <summary>
    /// 手机号码
    /// </summary>
    public string Phone { get; set; } = null!;

    /// <summary>
    /// 传真
    /// </summary>
    public string Fax { get; set; } = null!;

    /// <summary>
    /// 邮箱
    /// </summary>
    public string Email { get; set; } = null!;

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

    public long WareHouseId { get; set; }

    /// <summary>
    /// ERPid
    /// </summary>
    public long Erpid { get; set; }
}
