using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicTheTemplateMain
{
    public long Id { get; set; }

    public long BillTypeId { get; set; }

    public string Code { get; set; } = null!;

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

    public string Hnumber { get; set; } = null!;

    public string Hname { get; set; } = null!;

    public DateTime Hdate { get; set; }

    public string Maker { get; set; } = null!;

    public string Checker { get; set; } = null!;

    public DateTime CheckDate { get; set; }

    public string CloseMan { get; set; } = null!;

    public DateTime CloseDate { get; set; }
}
