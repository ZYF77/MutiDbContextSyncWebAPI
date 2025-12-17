using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysUser
{
    public long Id { get; set; }

    public string Account { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Name { get; set; } = null!;

    public short Sex { get; set; }

    public string Email { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public int UserType { get; set; }

    public string Avatar { get; set; } = null!;

    public string Signature { get; set; } = null!;

    public string RegistrationId { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public long CreateUserId { get; set; }

    public short Status { get; set; }

    public long EmployeeId { get; set; }

    public string Whids { get; set; } = null!;

    public long SupplierId { get; set; }

    /// <summary>
    /// 仓库ID
    /// </summary>
    public long WareHouseId { get; set; }

    public string Htype { get; set; } = null!;

    public DateTime ArrivalDate { get; set; }
}
