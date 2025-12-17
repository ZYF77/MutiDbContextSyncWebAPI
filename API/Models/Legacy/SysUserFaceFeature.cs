using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysUserFaceFeature
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string FaceFeature { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public long CreateUserId { get; set; }

    public byte[] FaceContent { get; set; } = null!;
}
