using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TechnologyRoutingInfo
{
    public long Id { get; set; }

    public long DeptId { get; set; }

    /// <summary>
    /// 库位
    /// </summary>
    public long ProjectId { get; set; }

    public int Serial { get; set; }

    public long MaterialId { get; set; }

    public long ProductMaterialId { get; set; }

    public long WireId { get; set; }

    public string WireType { get; set; } = null!;

    public string Diameter { get; set; } = null!;

    public string Color { get; set; } = null!;

    public decimal Length { get; set; }

    public long TerminalId1 { get; set; }

    public long SealId1 { get; set; }

    public long HeatShrinkTubeId1 { get; set; }

    public string HeatShrinkTubeRemark1 { get; set; } = null!;

    public decimal StripLength1 { get; set; }

    public decimal StripLengthMax1 { get; set; }

    public string Process1 { get; set; } = null!;

    public long TerminalId { get; set; }

    public long HeatShrinkTubeId { get; set; }

    public decimal PeelingLength { get; set; }

    public decimal StripLength { get; set; }

    public string Process { get; set; } = null!;

    public long TerminalId2 { get; set; }

    public long SealId2 { get; set; }

    public long HeatShrinkTubeId2 { get; set; }

    public string HeatShrinkTubeRemark2 { get; set; } = null!;

    public decimal StripLength2 { get; set; }

    public decimal StripLengthMax2 { get; set; }

    public string Process2 { get; set; } = null!;

    public long ProcessFlowId { get; set; }

    public int MinPackage { get; set; }

    public string MaterialArea { get; set; } = null!;

    public string ShippingArea { get; set; } = null!;

    public int IsCutting { get; set; }

    public int IsMark { get; set; }

    public int FalgAirBag { get; set; }

    /// <summary>
    /// ¹¤Ðò
    /// </summary>
    public long ProcessId { get; set; }

    public decimal StandardTime { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public DateTime ActiveDate { get; set; }

    public DateTime CloseDate { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public long? MovePositionId { get; set; }

    /// <summary>
    /// 半剥长度A
    /// </summary>
    public decimal HalfPeelLength1 { get; set; }

    /// <summary>
    /// 半剥长度B
    /// </summary>
    public decimal HalfPeelLength2 { get; set; }

    public string ProjectNo { get; set; } = null!;

    public string DrawingNo { get; set; } = null!;

    public virtual ICollection<TechnologyRoutingLv> TechnologyRoutingLvs { get; set; } = new List<TechnologyRoutingLv>();

    public virtual ICollection<TechnologyRoutingRemark> TechnologyRoutingRemarks { get; set; } = new List<TechnologyRoutingRemark>();
}
