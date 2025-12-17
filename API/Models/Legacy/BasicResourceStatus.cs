using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourceStatus
{
    public long Id { get; set; }

    public long ResourceId { get; set; }

    public int Status { get; set; }

    public long? WireId { get; set; }

    public long? TerminalId1 { get; set; }

    public long? TerminalId2 { get; set; }

    public string Operator { get; set; } = null!;

    public long? SealId1 { get; set; }

    public long? SealId2 { get; set; }

    public string? WireBarCode { get; set; }

    public string? TerminalBarCode1 { get; set; }

    public string? TerminalBarCode2 { get; set; }

    public string? SealBarCode1 { get; set; }

    public string? SealBarCode2 { get; set; }

    public DateTime? LastUpdateTimeWire { get; set; }

    public DateTime? HlastUpdateTimeTerminal1 { get; set; }

    public DateTime? HlastUpdateTimeTerminal2 { get; set; }

    public DateTime? HlastUpdateTimeSeal1 { get; set; }

    public DateTime? HlastUpdateTimeSeal2 { get; set; }

    public int? HlastUpdateQtyWire { get; set; }

    public int? HlastUpdateQtyTerminal1 { get; set; }

    public int? HlastUpdateQtyTerminal2 { get; set; }

    public int? HlastUpdateQtySeal1 { get; set; }

    public int? HlastUpdateQtySeal2 { get; set; }

    public long? PlanId { get; set; }

    public int? Qty { get; set; }

    public int? RunMark { get; set; }

    public DateTime? DownStartTime { get; set; }

    public DateTime? DownUpdateTime { get; set; }

    public long? HeatShrinkTubeId1 { get; set; }

    public long? HeatShrinkTubeId2 { get; set; }

    public string? HeatShrinkTubeBarCode1 { get; set; }

    public string? HeatShrinkTubeBarCode2 { get; set; }

    public DateTime? HlastUpdateTimeHeatShrinkTube1 { get; set; }

    public DateTime? HlastUpdateTimeHeatShrinkTube2 { get; set; }

    public int? HlastUpdateQtyHeatShrinkTube1 { get; set; }

    public int? HlastUpdateQtyHeatShrinkTube2 { get; set; }

    public long? MouldId1 { get; set; }

    public long? MouldId2 { get; set; }

    public string? MouldBarCode1 { get; set; }

    public string? MouldBarCode2 { get; set; }

    public DateTime? HlastUpdateTimeMould1 { get; set; }

    public DateTime? HlastUpdateTimeMould2 { get; set; }

    public int? HlastUpdateQtyMould1 { get; set; }

    public int? HlastUpdateQtyMould2 { get; set; }
}
