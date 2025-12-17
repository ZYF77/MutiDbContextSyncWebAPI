using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsNoBarcodeTransfer
{
    public long Id { get; set; }

    public long MaterialId { get; set; }

    public long WareHouseId { get; set; }

    public long BillId { get; set; }

    public long BillSubId { get; set; }

    public decimal Quantity { get; set; }

    public string BatchNum { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public long BillTypeId { get; set; }
}
