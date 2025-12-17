using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicBillTypeImportCol
{
    public long Id { get; set; }

    /// <summary>
    /// 单据类型
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 模板编码
    /// </summary>
    public string Field { get; set; } = null!;

    /// <summary>
    /// 模板名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 数据类型
    /// </summary>
    public string DataType { get; set; } = null!;

    /// <summary>
    /// 长度
    /// </summary>
    public int Length { get; set; }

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
