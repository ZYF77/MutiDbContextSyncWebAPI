using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicMaterialSupplierOut
{
    public long Id { get; set; }

    public long MaterialId { get; set; }

    public string Code { get; set; } = null!;

    public string Supplier { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
