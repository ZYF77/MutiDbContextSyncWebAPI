using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WfFormTempField
{
    public long Id { get; set; }

    public short? State { get; set; }

    public long? TempId { get; set; }

    public string? FieldType { get; set; }

    public string FieldId { get; set; } = null!;

    public string? FieldColumn { get; set; }

    public short? FieldOrder { get; set; }

    public string? FieldLabel { get; set; }

    public string? FieldDefault { get; set; }

    public bool? ShowInList { get; set; }

    public string? Placeholder { get; set; }

    public bool? Disabled { get; set; }

    public bool? Readonly { get; set; }

    public bool? Required { get; set; }

    public string Attribute { get; set; } = null!;

    public string? VerifyPattern { get; set; }

    public string? Width { get; set; }

    public bool? IsRemote { get; set; }

    public string? Options { get; set; }

    public short? RemoteType { get; set; }

    public string? RemoteDicType { get; set; }

    public string? RemoteView { get; set; }

    public string? RemoteViewLabel { get; set; }

    public string? RemoteViewValue { get; set; }

    public string? SwitchActiveValue { get; set; }

    public string? SwitchActiveLabel { get; set; }

    public string? SwitchOffValue { get; set; }

    public string? SwitchOffLabel { get; set; }

    public string? DateTimeDateType { get; set; }

    public bool? DateTimeIsRange { get; set; }

    public string? DateTimeFormat { get; set; }

    public long? SubId { get; set; }

    public string WaesBind { get; set; } = null!;

    public bool Hide { get; set; }

    public string TableSelectType { get; set; } = null!;

    public string TableSelectSql { get; set; } = null!;

    public string TableCols { get; set; } = null!;

    public string Color { get; set; } = null!;

    public decimal FontSize { get; set; }

    public string TextAlign { get; set; } = null!;

    public string TabId { get; set; } = null!;

    public int TabIndex { get; set; }

    public string TabData { get; set; } = null!;

    public int Offset { get; set; }

    public string DisabledCondition { get; set; } = null!;

    public string ReadonlyCondition { get; set; } = null!;

    public string HideCondition { get; set; } = null!;

    public string RequiredCondition { get; set; } = null!;

    public string CalculationFormula { get; set; } = null!;

    public string InputType { get; set; } = null!;
}
