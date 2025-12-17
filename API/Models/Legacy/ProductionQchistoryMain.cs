using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionQchistoryMain
{
    public long Id { get; set; }

    public long? HbillId { get; set; }

    public string? Hbarcode { get; set; }

    public string? Hresource { get; set; }

    public long? Hposition { get; set; }

    public string? HinterfaceId { get; set; }

    public int? Hstatus { get; set; }
}
