using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicLowStockSetting
{
    public long Id { get; set; }

    public long EntityId { get; set; }

    public long Whid { get; set; }

    public long AreaId { get; set; }

    public long MaterialId { get; set; }

    public long MaxQty { get; set; }

    public long SmallQty { get; set; }

    public long? TallyUserId { get; set; }
}
