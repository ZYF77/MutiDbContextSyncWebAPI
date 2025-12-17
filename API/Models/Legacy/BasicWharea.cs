using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicWharea
{
    public long? Id { get; set; }

    public long? Mainid { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }

    public long? CreateUserId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Remark { get; set; }

    public string? Colour { get; set; }

    public long? Acquisitionid { get; set; }
}
