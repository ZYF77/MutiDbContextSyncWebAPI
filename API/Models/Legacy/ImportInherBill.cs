using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ImportInherBill
{
    public string? BillCode { get; set; }

    public string? Model { get; set; }

    public string? Quantity { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? BarCode { get; set; }

    public string? Unit { get; set; }

    public string? LotNumber { get; set; }
}
