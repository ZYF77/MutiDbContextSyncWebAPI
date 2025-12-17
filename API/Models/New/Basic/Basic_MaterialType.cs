using System;

namespace API.Models.New.Basic;

public class Basic_MaterialType : BasicEntity
{
    public required string Code { get; set; }
    public required string Name { get; set; }
}
