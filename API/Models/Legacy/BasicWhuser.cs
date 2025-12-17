using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicWhuser
{
    public long Id { get; set; }

    /// <summary>
    /// 仓库编码
    /// </summary>
    public string Whid { get; set; } = null!;

    /// <summary>
    /// 人员ID
    /// </summary>
    public string Account { get; set; } = null!;

    /// <summary>
    /// 人员姓名
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 创建人
    /// </summary>
    public string CreateUserId { get; set; } = null!;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }
}
