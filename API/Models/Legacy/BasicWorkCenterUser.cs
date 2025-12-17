using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicWorkCenterUser
{
    public long Id { get; set; }

    public long? Mainid { get; set; }

    public long? Userid { get; set; }
}
