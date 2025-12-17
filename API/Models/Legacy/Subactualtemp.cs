using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class Subactualtemp
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public long SubId { get; set; }

    public long WareHouseId { get; set; }

    public long SupplierId { get; set; }

    public long MaterialId { get; set; }

    public string Barcode { get; set; } = null!;

    public string BatchNum { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal ActualQuantity { get; set; }

    public decimal ReceivedQuantity { get; set; }

    public decimal MinPackage { get; set; }

    public int Level { get; set; }

    public string Template { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public string Remark { get; set; } = null!;

    public string LotNumber { get; set; } = null!;
}
