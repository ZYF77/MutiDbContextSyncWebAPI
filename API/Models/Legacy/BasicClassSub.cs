using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicClassSub
{
    /// <summary>
    /// 主键Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 主表ID
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 班次顺序
    /// </summary>
    public int ClassNo { get; set; }

    /// <summary>
    /// 班次编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 班次名称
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
    /// 上班时间
    /// </summary>
    public string Begintime { get; set; } = null!;

    /// <summary>
    /// 下班时间
    /// </summary>
    public string Endtime { get; set; } = null!;

    /// <summary>
    /// 上班分钟数
    /// </summary>
    public int OnworkMins { get; set; }

    /// <summary>
    /// 休息分钟数
    /// </summary>
    public int OffworkMins { get; set; }

    /// <summary>
    /// 上班提前分钟数
    /// </summary>
    public int AdvOnworkMins { get; set; }

    /// <summary>
    /// 下班延迟分钟数
    /// </summary>
    public int DelayOffworkMins { get; set; }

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
