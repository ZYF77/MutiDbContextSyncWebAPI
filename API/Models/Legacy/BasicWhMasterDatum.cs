using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicWhMasterDatum
{
    /// <summary>
    /// 主键
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 工厂
    /// </summary>
    public long EntityId { get; set; }

    /// <summary>
    /// 库存地点
    /// </summary>
    public string Place { get; set; } = null!;

    /// <summary>
    /// 仓库号
    /// </summary>
    public string Whid { get; set; } = null!;

    /// <summary>
    /// 仓库号描述
    /// </summary>
    public string Whdescription { get; set; } = null!;

    /// <summary>
    /// 仓储类型
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// 仓位
    /// </summary>
    public string Whlocation { get; set; } = null!;

    /// <summary>
    /// 状态(S:成功，E:失败)
    /// </summary>
    public string Result { get; set; } = null!;

    /// <summary>
    /// SAP返回消息
    /// </summary>
    public string? Information { get; set; }

    /// <summary>
    /// 每一次同步SAP接口的时间
    /// </summary>
    public DateTime Time { get; set; }
}
