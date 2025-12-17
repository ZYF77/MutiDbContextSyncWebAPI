using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SyncResourceErr
{
    public long Id { get; set; }

    public string ResourceCode { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string Msg { get; set; } = null!;

    public DateTime MsgCreateDate { get; set; }

    public string MsgId { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
