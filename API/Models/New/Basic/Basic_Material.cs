using System;

namespace API.Models.New.Basic;

public class Basic_Material : BasicEntity
{
    public required string Code { get; set; } = string.Empty;
    public required string Name { get; set; } = string.Empty;
    public string Specs { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public decimal MinPackage { get; set; } = 0m;

    //Navigation property
    public Guid MaterialTypeId { get; set; }
    public Guid UnitId { get; set; }
}
