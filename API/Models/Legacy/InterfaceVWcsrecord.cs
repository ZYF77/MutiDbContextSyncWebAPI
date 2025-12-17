using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVWcsrecord
{
    public long Id { get; set; }

    public long TaskId { get; set; }

    public string TaskType { get; set; } = null!;

    public string FromWareAreaCode { get; set; } = null!;

    public string ToWareAreaCode { get; set; } = null!;

    public string PackCode { get; set; } = null!;
}
