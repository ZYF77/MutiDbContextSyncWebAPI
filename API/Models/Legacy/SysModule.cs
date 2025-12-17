using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysModule
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string Url { get; set; } = null!;

    public short AutoExpand { get; set; }

    public string IconName { get; set; } = null!;

    public short Status { get; set; }

    public short SortNo { get; set; }

    public long ParentId { get; set; }

    public string HotKey { get; set; } = null!;

    public string Code { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public long CreateUserId { get; set; }

    public short IsSystem { get; set; }

    public string NameZhTw { get; set; } = null!;

    public string NameEnUs { get; set; } = null!;

    public string NameViVn { get; set; } = null!;

    public short ShowType { get; set; }

    /// <summary>
    /// 菜单类型
    /// </summary>
    public short Type { get; set; }
}
