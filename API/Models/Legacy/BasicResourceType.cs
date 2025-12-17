using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourceType
{
    public long Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public long BillTypeId { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
