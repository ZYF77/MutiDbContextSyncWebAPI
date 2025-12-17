using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class EventCategory
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public long TypeId { get; set; }

    public long EntityId { get; set; }

    public short Status { get; set; }
}
