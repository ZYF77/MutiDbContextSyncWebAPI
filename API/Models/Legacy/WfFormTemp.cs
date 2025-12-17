using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WfFormTemp
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public short? Type { get; set; }

    public string? Description { get; set; }

    public long? CreateUserId { get; set; }

    public DateTime? CreateTime { get; set; }

    public short? Status { get; set; }

    public string ListSql { get; set; } = null!;

    public string BeforeSql { get; set; } = null!;

    public string AfterSql { get; set; } = null!;
}
