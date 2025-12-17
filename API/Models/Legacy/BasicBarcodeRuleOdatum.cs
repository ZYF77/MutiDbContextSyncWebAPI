using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicBarcodeRuleOdatum
{
    public long Id { get; set; }

    public string Otable { get; set; } = null!;

    public string OtableDesc { get; set; } = null!;

    public string Ofield { get; set; } = null!;

    public string OfieldDesc { get; set; } = null!;
}
