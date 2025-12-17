using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsQueryStnWlinfo
{
    public long Id { get; set; }

    /// <summary>
    /// 新生成Code
    /// </summary>
    public string BarCode { get; set; } = null!;

    /// <summary>
    /// 入库仓库ID
    /// </summary>
    public string WareAreaCode { get; set; } = null!;

    public decimal Weight { get; set; }

    public int ShapeCheckRes { get; set; }

    public int WcsisOk { get; set; }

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
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// bigint
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }
}
