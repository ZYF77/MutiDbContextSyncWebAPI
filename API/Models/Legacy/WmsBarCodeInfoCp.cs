using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsBarCodeInfoCp
{
    public int HinterId { get; set; }

    public string Hbarcode { get; set; } = null!;

    /// <summary>
    /// S,P,E(建立，在制，结束)
    /// </summary>
    public int Hstatus { get; set; }

    public int HitemId { get; set; }

    public int Hqty { get; set; }

    public string? HbatchNum { get; set; }

    public DateTime? HdateTime { get; set; }

    public string? Hmaker { get; set; }

    public string? HsparesBarCode { get; set; }

    public int? HsparesTypeId { get; set; }

    public int Hwmsstatus { get; set; }
}
