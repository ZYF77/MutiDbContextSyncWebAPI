using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class Temp
{
    public long Id { get; set; }

    public string BarCode { get; set; } = null!;

    public long SupplierId { get; set; }

    public long CustomerId { get; set; }

    public long WorkCenterId { get; set; }

    public int Level { get; set; }

    public string Template { get; set; } = null!;

    public long BillId { get; set; }

    public long BillSubId { get; set; }

    public long BillTypeId { get; set; }

    public long MaterialId { get; set; }

    public decimal Quantity { get; set; }

    public decimal MinPackage { get; set; }

    public string BatchNum { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public string Stage { get; set; } = null!;

    public string MaterialCodeBind { get; set; } = null!;

    public string BarCodeBind { get; set; } = null!;

    public decimal QuantityBind { get; set; }

    public DateTime ValidityDate { get; set; }

    public int Qcstatus { get; set; }

    public string TpbarCode { get; set; } = null!;

    public int Flag { get; set; }

    public string PackingBarCode { get; set; } = null!;

    public decimal QrbarCodeQty { get; set; }

    public string LotNumber { get; set; } = null!;
}
