using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionBarcodeIntreface
{
    public long Id { get; set; }

    public string BarCode { get; set; } = null!;

    public string ProductionNo { get; set; } = null!;

    public long ProcessId { get; set; }

    public long ResourceId { get; set; }

    public int Status { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public string Operator { get; set; } = null!;

    public string Result { get; set; } = null!;

    public int EquipStatus { get; set; }

    public long MaterialId { get; set; }

    public DateTime InterfaceTime { get; set; }

    public string SJson { get; set; } = null!;
}
