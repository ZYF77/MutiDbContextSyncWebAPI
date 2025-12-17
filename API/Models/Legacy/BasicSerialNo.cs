using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicSerialNo
{
    public string BillName { get; set; } = null!;

    public string BillType { get; set; } = null!;

    public string SerialCode { get; set; } = null!;

    public int SerialLength { get; set; }

    public string SerialPrefix { get; set; } = null!;
}
