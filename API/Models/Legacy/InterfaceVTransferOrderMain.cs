using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVTransferOrderMain
{
    public long Id { get; set; }

    public string OrgCode { get; set; } = null!;

    public DateTime BusinessDate { get; set; }

    public string TransInDocType { get; set; } = null!;

    public string TransferType { get; set; } = null!;

    public string Wmsno { get; set; } = null!;
}
