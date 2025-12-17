using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionPlan
{
    public long Id { get; set; }

    public long DemandId { get; set; }

    public int No { get; set; }

    public string BillCode { get; set; } = null!;

    public long DeptId { get; set; }

    public long ProcessId { get; set; }

    public DateTime Date { get; set; }

    public long ResourceId { get; set; }

    public long ClassId { get; set; }

    public long RoutingId { get; set; }

    public string ProductBatch { get; set; } = null!;

    public long MaterialId { get; set; }

    public decimal Qty { get; set; }

    public decimal CompleteQty { get; set; }

    public decimal StandardTime { get; set; }

    public decimal PlanTime { get; set; }

    public DateTime PlanStartDate { get; set; }

    public DateTime PlanEndDate { get; set; }

    public int Status { get; set; }

    public string Remark { get; set; } = null!;

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public long VersionId { get; set; }

    public string MaterialCode { get; set; } = null!;

    public string MaterialName { get; set; } = null!;

    public string WireCode { get; set; } = null!;

    public string WireName { get; set; } = null!;

    public string Terminal1Code { get; set; } = null!;

    public string Terminal1Name { get; set; } = null!;

    public string Terminal2Code { get; set; } = null!;

    public string Terminal2Name { get; set; } = null!;

    public string Seal1Code { get; set; } = null!;

    public string Seal1Name { get; set; } = null!;

    public string Seal2Code { get; set; } = null!;

    public string Seal2Name { get; set; } = null!;

    public long WireId { get; set; }

    public string WireType { get; set; } = null!;

    public string Diameter { get; set; } = null!;

    public decimal WireLength { get; set; }

    public long TerminalId1 { get; set; }

    public long TerminalId2 { get; set; }

    public long SealId1 { get; set; }

    public long SealId2 { get; set; }

    public string Process1 { get; set; } = null!;

    public string Process2 { get; set; } = null!;

    public int SwapTags { get; set; }

    public string Maker { get; set; } = null!;

    public DateTime MakerDate { get; set; }

    public long FlowId { get; set; }

    public long Bomid { get; set; }

    public decimal ResourceQty { get; set; }
}
