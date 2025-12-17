using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicProcess
{
    public long Id { get; set; }

    /// <summary>
    /// 工序编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 工序名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 停用标识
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

    public int IsPeople { get; set; }

    public int ClassSystem { get; set; }

    public int IsCheck { get; set; }

    public int ProcessNo { get; set; }
}
