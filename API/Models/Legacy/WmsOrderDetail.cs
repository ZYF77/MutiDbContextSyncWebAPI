using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsOrderDetail
{
    public long Id { get; set; }

    public string ProductionOrder { get; set; } = null!;

    public string Roll { get; set; } = null!;

    public decimal SumLen { get; set; }

    public decimal EachLength { get; set; }

    public string? Ltem { get; set; }

    public string? FabricName { get; set; }

    public string? LotRol { get; set; }

    public string? DefectBig { get; set; }

    public string? DefectSmall { get; set; }

    public decimal? QtyM { get; set; }

    public DateOnly? ManufacturingDate { get; set; }

    public string? NameOfVendor { get; set; }

    public string? CountryOfOrigin { get; set; }

    public string? NameGoods { get; set; }

    public string? Content1 { get; set; }

    public decimal? Width { get; set; }

    public string? MillNo { get; set; }

    public string? RollNumber { get; set; }

    public string? GrossWeight { get; set; }

    public string? DyeLot { get; set; }

    public string? Yardage { get; set; }

    public string? Design { get; set; }

    public string? Net { get; set; }

    public string? BNo { get; set; }

    public string? Remark { get; set; }

    public string? Remark1 { get; set; }

    public string? Remark2 { get; set; }

    public string? Remark3 { get; set; }

    public string? Remark4 { get; set; }

    public string? Remark5 { get; set; }

    public string? Remark6 { get; set; }

    public string? Remark7 { get; set; }

    public string? Remark8 { get; set; }

    public string? Remark9 { get; set; }

    public string? Remark10 { get; set; }

    /// <summary>
    /// 单据状态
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
}
