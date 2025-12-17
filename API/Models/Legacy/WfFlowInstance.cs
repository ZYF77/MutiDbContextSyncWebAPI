using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WfFlowInstance
{
    public long Id { get; set; }

    public long FormId { get; set; }

    public long TempId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string ExtenedData { get; set; } = null!;

    public string ReceiverIds { get; set; } = null!;

    public string CurrentStepName { get; set; } = null!;

    public long CurrentStepNumber { get; set; }

    public int CanCheckMyself { get; set; }

    public long CreateUserId { get; set; }

    public string CreateUserName { get; set; } = null!;

    public DateTime CreateTime { get; set; }

    public DateTime FinishTime { get; set; }

    public int ReceiveType { get; set; }

    public string ReceiverNames { get; set; } = null!;

    public int Status { get; set; }

    public int IsFree { get; set; }

    public long FlowTypeId { get; set; }

    public long BillId { get; set; }
}
