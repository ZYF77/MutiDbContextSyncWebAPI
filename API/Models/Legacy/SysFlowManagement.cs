using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysFlowManagement
{
    public int HinterId { get; set; }

    public string HbillType { get; set; } = null!;

    public int HflowId { get; set; }

    public int Horder { get; set; }
}
