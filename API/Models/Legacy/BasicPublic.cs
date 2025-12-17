using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicPublic
{
    public int HitemId { get; set; }

    public string Hcontent { get; set; } = null!;

    /// <summary>
    /// 1是支援来源
    /// </summary>
    public int Htype { get; set; }

    public int? Hstatus { get; set; }
}
