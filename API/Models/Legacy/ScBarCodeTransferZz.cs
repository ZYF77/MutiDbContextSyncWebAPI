using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScBarCodeTransferZz
{
    public long Id { get; set; }

    public int TransferId { get; set; }

    public long ResourceId { get; set; }

    public long MaterialId { get; set; }

    public long PositionId { get; set; }

    public string BarCode { get; set; } = null!;

    public decimal Qty { get; set; }

    public string BatchNum { get; set; } = null!;

    public long BillId { get; set; }

    public long BillType { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public string Maker { get; set; } = null!;

    public DateTime DateTime { get; set; }
}
