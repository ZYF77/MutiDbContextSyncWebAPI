using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScVTechnologyRoutingInfo
{
    public long Id { get; set; }

    public long MaterialId { get; set; }

    public string? MaterialCode { get; set; }

    public string? MaterialType { get; set; }

    public long WireId { get; set; }

    public string WireType { get; set; } = null!;

    public string Diameter { get; set; } = null!;

    public string? WireCode { get; set; }

    public string? WireModel { get; set; }

    public string Color { get; set; } = null!;

    public decimal Length { get; set; }

    public long TerminalId1 { get; set; }

    public string? TerminalCode1 { get; set; }

    public string? TerminalName1 { get; set; }

    public long SealId1 { get; set; }

    public string? SealCode1 { get; set; }

    public string? SealName1 { get; set; }

    public long HeatShrinkTubeId1 { get; set; }

    public string? HeatShrinkTubeCode1 { get; set; }

    public string? HeatShrinkTubeName1 { get; set; }

    public long TerminalId { get; set; }

    public string? TerminalCode { get; set; }

    public string? TerminalName { get; set; }

    public long HeatShrinkTubeId { get; set; }

    public string? HeatShrinkTubeCode { get; set; }

    public string? HeatShrinkTubeName { get; set; }

    public long TerminalId2 { get; set; }

    public string? TerminalCode2 { get; set; }

    public string? TerminalName2 { get; set; }

    public long SealId2 { get; set; }

    public string? SealCode2 { get; set; }

    public string? SealName2 { get; set; }

    public long HeatShrinkTubeId2 { get; set; }

    public string? HeatShrinkTubeCode2 { get; set; }

    public string? HeatShrinkTubeName2 { get; set; }

    public decimal StripLength1 { get; set; }

    public decimal StripLength { get; set; }

    public decimal StripLength2 { get; set; }

    public decimal PeelingLength { get; set; }

    public decimal HalfPeelLength1 { get; set; }

    public decimal HalfPeelLength2 { get; set; }

    public string MaterialArea { get; set; } = null!;

    public string ProjectCode { get; set; } = null!;

    public string ProjectName { get; set; } = null!;

    public string Process1 { get; set; } = null!;

    public string Process { get; set; } = null!;

    public string Process2 { get; set; } = null!;

    public int MinPackage { get; set; }

    public long ProcessFlowId { get; set; }

    public string? RoutingFlowCode { get; set; }

    public string? RoutingFlowName { get; set; }

    public string? RoutingFlowRemark { get; set; }

    public string? ActiveDate { get; set; }

    public string? CloseDate { get; set; }

    public long? ProductMaterialId { get; set; }

    public string? ProductMaterialCode { get; set; }

    public string? ProductMaterialName { get; set; }

    public string ColorStd1 { get; set; } = null!;

    public string ColorStd2 { get; set; } = null!;
}
