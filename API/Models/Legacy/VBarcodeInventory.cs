using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VBarcodeInventory
{
    public long HmaterialId { get; set; }

    public string MaterialCode { get; set; } = null!;

    public string MaterialName { get; set; } = null!;

    public string MaterialModel { get; set; } = null!;

    public string Hbarcode { get; set; } = null!;

    public string HbatchNum { get; set; } = null!;

    public decimal Hqty { get; set; }

    public long HwhpositionId { get; set; }

    public string? Whcode { get; set; }

    public string? Whname { get; set; }

    public int HareaId { get; set; }

    public string Wacode { get; set; } = null!;

    public string Waname { get; set; } = null!;
}
