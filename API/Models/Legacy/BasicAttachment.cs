using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicAttachment
{
    public long Id { get; set; }

    public string FileName { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long ContentLength { get; set; }

    public string Url { get; set; } = null!;

    public short PageCount { get; set; }

    public short ConvertResult { get; set; }

    public string FileFullpath { get; set; } = null!;

    public string Version { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string RelativeUrl { get; set; } = null!;
}
