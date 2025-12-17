using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionTaskBillSubMaterial
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 序号
    /// </summary>
    public int HsubNo { get; set; }

    /// <summary>
    /// 任务工序ID
    /// </summary>
    public long HtaskBillSubId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long HmaterialId { get; set; }

    public int HisKeyParts { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Hremark { get; set; } = null!;

    public decimal Hqty { get; set; }

    /// <summary>
    /// 创建人ID
    /// </summary>
    public long? HcreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? HcreateDate { get; set; }

    /// <summary>
    /// 最后修改人ID
    /// </summary>
    public long? HlastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime? HlastUpdateDate { get; set; }

    /// <summary>
    /// 工装条码
    /// </summary>
    public string? HboxBarcode { get; set; }

    public long? HtaskBillId { get; set; }
}
