using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TechnologyProcess
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工序编码
    /// </summary>
    public string Hnumber { get; set; } = null!;

    /// <summary>
    /// 工序名称
    /// </summary>
    public string Hname { get; set; } = null!;

    /// <summary>
    /// 停用标识
    /// </summary>
    public int Hstopflag { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Hremark { get; set; } = null!;

    /// <summary>
    /// 创建人ID
    /// </summary>
    public long? HcreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? HcreateDate { get; set; }

    /// <summary>
    /// 最后修改人ID
    /// </summary>
    public long? HlastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime? HlastUpdateDate { get; set; }

    public int? Htype { get; set; }
}
