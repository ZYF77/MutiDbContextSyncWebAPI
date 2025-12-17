using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ArPendingApproval
{
    public long Id { get; set; }

    public long BillId { get; set; }

    public string BillCode { get; set; } = null!;

    public long BillTypeId { get; set; }

    public DateTime BillDate { get; set; }

    public string Remark { get; set; } = null!;

    public long CreateUserId { get; set; }

    public string KeyValue { get; set; } = null!;

    public long ApprovalUserId { get; set; }

    public long ModuleId { get; set; }

    public long UserId { get; set; }
}
