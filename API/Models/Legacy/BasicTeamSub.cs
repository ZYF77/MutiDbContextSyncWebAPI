using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicTeamSub
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public long? UserId { get; set; }

    public DateTime? EntryDate { get; set; }

    public DateTime? QuitDate { get; set; }

    public int? Status { get; set; }

    public string? Remark { get; set; }
}
