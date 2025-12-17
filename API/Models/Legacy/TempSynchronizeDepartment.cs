using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizeDepartment
{
    public string Departmentid { get; set; } = null!;

    public string Departmentname { get; set; } = null!;

    public string? Upperdepartment { get; set; }

    public string? Remark { get; set; }
}
