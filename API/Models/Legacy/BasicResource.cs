using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResource
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public long WorkCenterId { get; set; }

    public long PositionId { get; set; }

    public long WareHouseId { get; set; }

    /// <summary>
    /// 停用标识
    /// </summary>
    public int Stopflag { get; set; }

    public decimal WorkTimes { get; set; }

    public string Operator { get; set; } = null!;

    public string KomaxPara { get; set; } = null!;

    public int ConfirmStock { get; set; }

    public decimal Proportion { get; set; }

    public string Explain { get; set; } = null!;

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

    public int Type { get; set; }

    public virtual ICollection<BasicResourceDown> BasicResourceDowns { get; set; } = new List<BasicResourceDown>();
}
