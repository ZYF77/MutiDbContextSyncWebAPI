using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempImportCgdd
{
    public string Mtrid { get; set; } = null!;

    public string Mtrname { get; set; } = null!;

    public double Orderqty { get; set; }
}
