using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class AsrsTaskMain
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 任务Id
    /// </summary>
    public string TaskId { get; set; } = null!;

    /// <summary>
    /// 托盘码
    /// </summary>
    public string TpbarCode { get; set; } = null!;

    /// <summary>
    /// 仓库编码
    /// </summary>
    public string WareHouseCode { get; set; } = null!;

    /// <summary>
    /// 起始位置
    /// </summary>
    public string BeginPoint { get; set; } = null!;

    /// <summary>
    /// 结束位置
    /// </summary>
    public string EndPoint { get; set; } = null!;

    /// <summary>
    /// 执行结果(1.正常完成,2.手动完成,3.取消执行,4.未启动,5.执行中,6.出错)
    /// </summary>
    public string Result { get; set; } = null!;

    /// <summary>
    /// 操作员
    /// </summary>
    public string Operator { get; set; } = null!;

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
    /// 任务类型
    /// </summary>
    public string TaskType { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public long? BillId { get; set; }
}
