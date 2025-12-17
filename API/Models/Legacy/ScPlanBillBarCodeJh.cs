using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScPlanBillBarCodeJh
{
    public long HinterId { get; set; }

    public long HplanId { get; set; }

    public string Hbarcode { get; set; } = null!;

    public long HitemId { get; set; }

    public string HitemNumber { get; set; } = null!;

    public DateTime? Hdatetime { get; set; }

    public string? Hcpbarcode { get; set; }
}
