using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicWareHouseErp
{
    /// <summary>
    /// id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 库位ID
    /// </summary>
    public long WareHouse { get; set; }

    public long Erpid { get; set; }
}
