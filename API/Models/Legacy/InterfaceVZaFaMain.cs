using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVZaFaMain
{
    public long Id { get; set; }

    public DateOnly BusinessDate { get; set; }

    public string? MiscShipDocType { get; set; }
}
