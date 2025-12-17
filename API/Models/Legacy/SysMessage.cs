using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysMessage
{
    public long Id { get; set; }

    public string Title { get; set; } = null!;

    public string MsgType { get; set; } = null!;

    public string MsgContent { get; set; } = null!;

    public string FromTable { get; set; } = null!;

    public long FromPkid { get; set; }

    public long FromUserId { get; set; }

    public long ToUserId { get; set; }

    public long ToRoleId { get; set; }

    public long ToDeptId { get; set; }

    public DateTime RecordTime { get; set; }

    public DateTime SendTime { get; set; }

    /// <summary>
    /// 0未发送，1发送成功，2发送失败，3已撤回，4已读，5已确认，6已完成
    /// </summary>
    public short SendStatus { get; set; }

    public string MsgData { get; set; } = null!;
}
