using System;

namespace VietAITravel.Api.Entities;

public class Region
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public Region? Parent { get; set; }
}
