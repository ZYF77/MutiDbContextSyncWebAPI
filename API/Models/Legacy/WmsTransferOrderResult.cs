using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsTransferOrderResult
{
    public long Id { get; set; }

    public string BillCode { get; set; } = null!;

    public long BillTypeId { get; set; }

    public long ProductionMaterialId { get; set; }

    public long ProductionOrderSubId { get; set; }

    public long ProductionOrderMainId { get; set; }

    public long NextProductionOrderMainId { get; set; }

    public long NextProductionOrderSubId { get; set; }

    public long NextProductionMaterialId { get; set; }

    public long ProductionOrderMainId2 { get; set; }

    public long ProductionOrderSubId2 { get; set; }

    public int SupernovaCheck { get; set; }

    public DateTime BillDate { get; set; }

    public string SyncRemark { get; set; } = null!;

    public string SyncNo { get; set; } = null!;

    public int SyncStatus { get; set; }

    public string AttachmentFile { get; set; } = null!;

    public string SyncStatus1 { get; set; } = null!;

    public string ProductionBillCode { get; set; } = null!;

    public string ProductionMaterialCode { get; set; } = null!;

    public string ProductionMaterialName { get; set; } = null!;

    public string ProductionMaterialSpecs { get; set; } = null!;

    public string ProductionMaterialModel { get; set; } = null!;

    public string ProductionMaterialDrawingNo { get; set; } = null!;

    public string ProductionMaterialVersion { get; set; } = null!;

    public string NextProductionBillCode { get; set; } = null!;

    public string NextProductionMaterialCode { get; set; } = null!;

    public string NextProductionMaterialName { get; set; } = null!;

    public string NextProductionMaterialSpecs { get; set; } = null!;

    public string NextProductionMaterialModel { get; set; } = null!;

    public string NextProductionMaterialDrawingNo { get; set; } = null!;

    public string NextProductionMaterialVersion { get; set; } = null!;

    public long OutWareHouseId { get; set; }

    public decimal CollectingQuantity { get; set; }

    public string OutWareHouseName { get; set; } = null!;

    public long InWareHouseId { get; set; }

    public string InWareHouseName { get; set; } = null!;

    public int Type { get; set; }

    public int SourceType { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public DateTime CreateDate { get; set; }

    public long CreateUserId { get; set; }

    public string CreateUserAccount { get; set; } = null!;

    public string CreateUserName { get; set; } = null!;

    public DateTime LastUpdateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public string LastUpdateUserAccount { get; set; } = null!;

    public string LastUpdateUserName { get; set; } = null!;

    public string DeptName { get; set; } = null!;

    public string ReasonName { get; set; } = null!;

    public string MaterialCode { get; set; } = null!;

    public string MaterialName { get; set; } = null!;

    public string MaterialModel { get; set; } = null!;

    public string MaterialVersion { get; set; } = null!;

    public string UnitName { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal ActualQuantity { get; set; }
}
