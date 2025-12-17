using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsLineReturnMain
{
    public long Id { get; set; }

    public string BillCode { get; set; } = null!;

    public long BillTypeId { get; set; }

    public DateOnly BillDate { get; set; }

    public long DeptId { get; set; }

    public long WorkCenterId { get; set; }

    public long FromWareHouseId { get; set; }

    public long ToWareHouseId { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
