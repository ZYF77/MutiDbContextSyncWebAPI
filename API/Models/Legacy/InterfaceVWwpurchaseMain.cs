using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVWwpurchaseMain
{
    public long Id { get; set; }

    public string OrgCode { get; set; } = null!;

    public string RcvDocType { get; set; } = null!;
}
