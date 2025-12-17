using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsTransferOrderMain
{
    public long Id { get; set; }

    public string BillCode { get; set; } = null!;

    /// <summary>
    /// 单据类型
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 单据日期
    /// </summary>
    public DateOnly BillDate { get; set; }

    /// <summary>
    /// 出库仓库
    /// </summary>
    public long OutWareHouseId { get; set; }

    /// <summary>
    /// 入库仓库
    /// </summary>
    public long InWareHouseId { get; set; }

    /// <summary>
    /// 类型（0 一步法 1 两步法）
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 状态
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建日期
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后更新人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 来源类型（0：后台，1：app）
    /// </summary>
    public int SourceType { get; set; }

    /// <summary>
    /// 生产订单子表ID
    /// </summary>
    public long ProductionOrderMainId { get; set; }

    /// <summary>
    /// 生产订单主表Id
    /// </summary>
    public long ProductionOrderSubId { get; set; }

    /// <summary>
    /// 领用套数
    /// </summary>
    public decimal CollectingQuantity { get; set; }

    /// <summary>
    /// 部门
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// 领用类型
    /// </summary>
    public long ReasonId { get; set; }

    /// <summary>
    /// 成品ID
    /// </summary>
    public long ProductionMaterialId { get; set; }

    public int SyncStatus { get; set; }

    /// <summary>
    /// 生产订单子表ID
    /// </summary>
    public long NextProductionOrderMainId { get; set; }

    /// <summary>
    /// 生产订单主表Id
    /// </summary>
    public long NextProductionOrderSubId { get; set; }

    /// <summary>
    /// 成品ID
    /// </summary>
    public long NextProductionMaterialId { get; set; }

    public string SyncRemark { get; set; } = null!;

    public string SyncNo { get; set; } = null!;

    /// <summary>
    /// 项目ID
    /// </summary>
    public long ProjectId { get; set; }

    public long FlowTempId { get; set; }

    public long ProductionOrderMainId2 { get; set; }

    public long ProductionOrderSubId2 { get; set; }

    /// <summary>
    /// 是否允许超发
    /// </summary>
    public int SupernovaCheck { get; set; }

    public long ApprovalUserId { get; set; }

    /// <summary>
    /// 是否先进先出
    /// </summary>
    public int FirstBatchFlag { get; set; }

    public string AttachmentFile { get; set; } = null!;

    /// <summary>
    /// 出料口
    /// </summary>
    public long ClkareaId { get; set; }

    /// <summary>
    /// 前后出货标识：1-前出货，0-后出货
    /// </summary>
    public bool IsFrontShipping { get; set; }

    public long BillId { get; set; }
}
