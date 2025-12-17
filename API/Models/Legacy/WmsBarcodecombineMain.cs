using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsBarcodecombineMain
{
    public long Id { get; set; }

    public string SourceBarCode { get; set; } = null!;

    public long Type { get; set; }

    public string Remark { get; set; } = null!;

    public long Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public long DeptId { get; set; }
}
