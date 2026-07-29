using System;

namespace VietAITravel.Api.Entities;

public class SystemSetting
{
    public Guid Id { get; set; }
    public string Key { get; set; } = null!;
    public string Value { get; set; } = null!;
    public string? Description { get; set; }
    public string Group { get; set; } = "General";
    public DateTime UpdatedAt { get; set; }
}
