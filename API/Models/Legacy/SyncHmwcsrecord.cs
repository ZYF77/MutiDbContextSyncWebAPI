using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SyncHmwcsrecord
{
    public long Id { get; set; }

    public long BillTypeId { get; set; }

    public long BillId { get; set; }

    public long MaterialId { get; set; }

    public string BarCode { get; set; } = null!;

    public string TaskNo { get; set; } = null!;

    public string TaskType { get; set; } = null!;

    public string FromWareAreaCode { get; set; } = null!;

    public string ToWareAreaCode { get; set; } = null!;

    public long ToWareAreaId { get; set; }

    public string PackCode { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public string Remark { get; set; } = null!;

    public decimal Weight { get; set; }

    public int Priority { get; set; }

    public long WareHouseId { get; set; }

    public string MaterialCode { get; set; } = null!;

    public long QueryStnWlinfoId { get; set; }
}
