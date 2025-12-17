using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysMesAuthority
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    /// <summary>
    /// 1:正常验证，0：不验证了
    /// </summary>
    public int Status { get; set; }

    public string Code { get; set; } = null!;

    public string? Htype { get; set; }

    public string? Hurl { get; set; }

    public string? Hicon { get; set; }
}
