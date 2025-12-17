using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicMaxnum
{
    public int Id { get; set; }

    public string KeyContent { get; set; } = null!;

    public int NowNumber { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }
}
