using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SystemWebApiSetting
{
    public long Id { get; set; }

    public string WebApiUrl { get; set; } = null!;

    public string RequestHeader { get; set; } = null!;

    public string RequestBoby { get; set; } = null!;

    public string SourceTable { get; set; } = null!;

    public string JsonTable { get; set; } = null!;

    public string SourceColumn { get; set; } = null!;

    public string JsonColumn { get; set; } = null!;

    public string TableSubName { get; set; } = null!;

    public string TableSubColumn { get; set; } = null!;

    public string WebApiType { get; set; } = null!;

    public int TableStatus { get; set; }

    public int Status { get; set; }

    public string SyncCode { get; set; } = null!;

    public string WebApiName { get; set; } = null!;
}
