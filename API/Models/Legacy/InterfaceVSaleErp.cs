using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVSaleErp
{
    public long Id { get; set; }

    public string ShipDocTypeId { get; set; } = null!;

    public DateOnly ShipDate { get; set; }

    public DateTime ShipConfirmDate { get; set; }
}
