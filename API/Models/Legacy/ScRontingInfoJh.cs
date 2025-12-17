using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScRontingInfoJh
{
    public long HinterId { get; set; }

    public long HcpitemId { get; set; }

    public long HitemId1 { get; set; }

    public long HitemId2 { get; set; }

    public long HitemId3 { get; set; }

    public long HitemId4 { get; set; }

    public long HitemId5 { get; set; }

    public string HsixCode { get; set; } = null!;

    public string Hdxxh1 { get; set; } = null!;

    public string Hdxxh2 { get; set; } = null!;

    public decimal HfrontLength { get; set; }

    public decimal HbackLengthMin { get; set; }

    public decimal HbackLengthMax { get; set; }

    public decimal Hjjmin { get; set; }

    public decimal Hjjstd { get; set; }

    public decimal Hjjmax { get; set; }

    public long Hdz1 { get; set; }

    public long Hdz2 { get; set; }

    public string Hsimilarity { get; set; } = null!;

    public string Hremark { get; set; } = null!;

    public long NewMesId { get; set; }

    /// <summary>
    /// 脱绞尺寸最小值
    /// </summary>
    public decimal UntwistMin { get; set; }

    /// <summary>
    /// 脱绞尺寸标准值
    /// </summary>
    public decimal UntwistStd { get; set; }

    /// <summary>
    /// 脱绞尺寸最大值
    /// </summary>
    public decimal UntwistMax { get; set; }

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
}
