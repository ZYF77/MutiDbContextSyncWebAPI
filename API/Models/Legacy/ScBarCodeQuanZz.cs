using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScBarCodeQuanZz
{
    public long Id { get; set; }

    public long MaterialId { get; set; }

    public long PositionId { get; set; }

    public string BarCode { get; set; } = null!;

    public long FlowId { get; set; }

    public long BillId { get; set; }

    public int Status { get; set; }

    public DateTime DateTime { get; set; }
}
