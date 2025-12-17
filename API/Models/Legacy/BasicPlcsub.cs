using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicPlcsub
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public long? AcquisitionId { get; set; }

    public string? Hkey { get; set; }

    public string Hvalue { get; set; } = null!;

    public int? Type { get; set; }

    public int Status { get; set; }

    public DateTime HlastUpdateDate { get; set; }

    public int DataType { get; set; }
}
