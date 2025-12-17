using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TechnologyRoutingSubMaterial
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
    /// 工艺路线子表ID
    /// </summary>
    public long HroutingSubId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long HmaterialId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Hremark { get; set; } = null!;

    /// <summary>
    /// 用量
    /// </summary>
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

    public int? HisKeyParts { get; set; }

    public long? HareaId { get; set; }

    public decimal? HminQty { get; set; }
}
