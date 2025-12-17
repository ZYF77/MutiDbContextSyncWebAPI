using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourcePara
{
    public long Id { get; set; }

    public long BillTypeId { get; set; }

    /// <summary>
    /// 生产资源
    /// </summary>
    public long ResourceId { get; set; }

    /// <summary>
    /// 最小线径
    /// </summary>
    public decimal MinWire { get; set; }

    /// <summary>
    /// 最大线径
    /// </summary>
    public decimal MaxWire { get; set; }

    /// <summary>
    /// 线径公差最小值
    /// </summary>
    public decimal MinWireTol { get; set; }

    /// <summary>
    /// 线径公差最大值
    /// </summary>
    public decimal MaxWireTol { get; set; }

    /// <summary>
    /// 线长最小值
    /// </summary>
    public decimal MinWireLen { get; set; }

    /// <summary>
    /// 线长最大值
    /// </summary>
    public decimal MaxWireLen { get; set; }

    /// <summary>
    /// 塞轨个数
    /// </summary>
    public int SealRail { get; set; }

    /// <summary>
    /// 压接机个数
    /// </summary>
    public int Press { get; set; }

    /// <summary>
    /// 合并压接
    /// </summary>
    public int FalgMerge { get; set; }

    /// <summary>
    /// 气囊线
    /// </summary>
    public int FalgAirBag { get; set; }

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
