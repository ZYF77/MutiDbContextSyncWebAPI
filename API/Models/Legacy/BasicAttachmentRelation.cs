using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicAttachmentRelation
{
    public long Id { get; set; }

    public long AttachmentId { get; set; }

    public string TableName { get; set; } = null!;

    public long TableId { get; set; }

    public string TypeName { get; set; } = null!;

    public string Version { get; set; } = null!;

    public string Description { get; set; } = null!;

    public long ProcessId { get; set; }

    public long ResourceId { get; set; }
}
