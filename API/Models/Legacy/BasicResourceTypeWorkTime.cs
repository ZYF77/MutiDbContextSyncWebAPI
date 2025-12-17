using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourceTypeWorkTime
{
    public long Id { get; set; }

    public long ResourceTypeId { get; set; }

    public decimal MinWireLen { get; set; }

    public decimal MaxWireLen { get; set; }

    /// <summary>
    /// 开线工时
    /// </summary>
    public decimal CuttingTime { get; set; }

    /// <summary>
    /// 单压工时
    /// </summary>
    public decimal ManualTime { get; set; }

    /// <summary>
    /// 双压工时
    /// </summary>
    public decimal ManualsTime { get; set; }

    /// <summary>
    /// 单塞工时
    /// </summary>
    public decimal SealTime { get; set; }

    /// <summary>
    /// 双塞工时
    /// </summary>
    public decimal SealsTime { get; set; }

    /// <summary>
    /// 单压单塞工时
    /// </summary>
    public decimal SealManualTime { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
