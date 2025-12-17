using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicClassMain
{
    /// <summary>
    /// 主键Id
    /// </summary>
    public long Id { get; set; }

    public long BillTypeId { get; set; }

    /// <summary>
    /// 班制编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 班制描述
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 启用标识
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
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
    /// 最后修改人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }
}
