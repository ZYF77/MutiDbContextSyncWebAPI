using System;
using API.Shared.Enum;

namespace API.Models.New.Basic;

public class BasicEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public long LegacyId { get; set; }
    public string Remark { get; set; } = string.Empty;
    public BasicStatus Status { get; set; } = BasicStatus.Nomal;
    public Guid CreateUserId { get; set; } = Guid.CreateVersion7();
    public DateTime CreateDate { get; set; } = DateTime.UtcNow;
    public Guid LastUpdateUserId { get; set; } = Guid.CreateVersion7();
    public DateTime LastUpdateDate { get; set; } = DateTime.UtcNow;

}
