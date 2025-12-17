using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScBarCodeInfoZz
{
    public long Id { get; set; }

    public string BarCode { get; set; } = null!;

    public decimal Qty { get; set; }

    public long MaterialId { get; set; }

    public long FlowId { get; set; }

    public long BillId { get; set; }

    public long BillTypeId { get; set; }

    public byte[]? Version { get; set; }

    public string ReplaceBarcode { get; set; } = null!;

    public string Remark { get; set; } = null!;

    /// <summary>
    /// S,P,E(建立，在制，结束)
    /// </summary>
    public int Status { get; set; }

    public DateTime DateTime { get; set; }

    public long WorkCenterId { get; set; }
}
