using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 物料档案
/// </summary>
public partial class BasicMaterial
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 物料名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 规格
    /// </summary>
    public string Specs { get; set; } = null!;

    /// <summary>
    /// 型号
    /// </summary>
    public string Model { get; set; } = null!;

    /// <summary>
    /// 物料分类ID
    /// </summary>
    public long MaterialTypeId { get; set; }

    /// <summary>
    /// 图号
    /// </summary>
    public string DrawingNo { get; set; } = null!;

    /// <summary>
    /// 单位ID
    /// </summary>
    public long UnitId { get; set; }

    /// <summary>
    /// 辅助单位ID
    /// </summary>
    public long AuxUnitId { get; set; }

    /// <summary>
    /// 主副换算
    /// </summary>
    public decimal UnitRelation { get; set; }

    /// <summary>
    /// 最小包装量
    /// </summary>
    public decimal MinPackage { get; set; }

    /// <summary>
    /// 是否外购(0否,1是)
    /// </summary>
    public int PurchaseFlag { get; set; }

    /// <summary>
    /// 是否生产(0否,1是)
    /// </summary>
    public int ProductionFlag { get; set; }

    /// <summary>
    /// 是否委外生产(0否,1是)
    /// </summary>
    public int EntrustFlag { get; set; }

    /// <summary>
    /// 是否条码拆分(0否,1是)
    /// </summary>
    public int SplitFlag { get; set; }

    /// <summary>
    /// 是否来料检验(0否,1是)
    /// </summary>
    public int Iqcflag { get; set; }

    /// <summary>
    /// 是否ERP同步(0否,1是)
    /// </summary>
    public int SyncFlag { get; set; }

    /// <summary>
    /// 长
    /// </summary>
    public decimal SizeLength { get; set; }

    /// <summary>
    /// 宽
    /// </summary>
    public decimal SizeWidth { get; set; }

    /// <summary>
    /// 高
    /// </summary>
    public decimal SizeHeight { get; set; }

    /// <summary>
    /// 最高安全库存
    /// </summary>
    public decimal MaxSafeStock { get; set; }

    /// <summary>
    /// 最低安全库存
    /// </summary>
    public decimal MinSafeStock { get; set; }

    /// <summary>
    /// 有效期
    /// </summary>
    public int Validity { get; set; }

    /// <summary>
    /// 版本
    /// </summary>
    public string Version { get; set; } = null!;

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 停用标记(0启用,1停用)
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

    /// <summary>
    /// 检验模板Id
    /// </summary>
    public long TemplateMainId { get; set; }

    public long CircularPackagingVerification { get; set; }

    public string ProductionType { get; set; } = null!;

    /// <summary>
    /// ERPid
    /// </summary>
    public long Erpid { get; set; }

    public string? HitemType { get; set; }

    public int? HinvsortId { get; set; }

    public bool? HstopFlag { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark1 { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark2 { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark3 { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark4 { get; set; }

    public string? Hwhposition { get; set; }

    public string? HcurName { get; set; }

    public string? HcusName { get; set; }

    public decimal? CostPrice { get; set; }

    public decimal? SalePrice { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public decimal? SafeStock { get; set; }

    public int? QadUpload { get; set; }

    public decimal? Qty2Kg { get; set; }

    public string? Smcpcr { get; set; }

    public string? LearPcr { get; set; }

    public string? ComponentsId { get; set; }

    public DateTime? StopDateTime { get; set; }

    public DateTime? LastProDate { get; set; }

    public int? NeedCircuit { get; set; }

    public int? Moq { get; set; }

    public string? VersionId1 { get; set; }

    /// <summary>
    /// 客户Id
    /// </summary>
    public long? CustomerId { get; set; }
}
