using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVTransferOrderSub
{
    public long Id { get; set; }

    public string? ItemCode { get; set; }

    public string? ItemVersion { get; set; }

    public string? TransOutWh { get; set; }

    public string? TransInWh { get; set; }

    public decimal CostUomqty { get; set; }
}
