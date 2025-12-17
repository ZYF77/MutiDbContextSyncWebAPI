using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VProductionTeamRecordSubEmployee
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public long UserId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int? Status { get; set; }
}
