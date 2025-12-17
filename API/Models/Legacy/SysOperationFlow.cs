using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysOperationFlow
{
    public int HinterId { get; set; }

    public string Hnumber { get; set; } = null!;

    public string Hname { get; set; } = null!;

    public int Hstatus { get; set; }

    public string Hwhcode { get; set; } = null!;

    public string HareaCode { get; set; } = null!;
}
