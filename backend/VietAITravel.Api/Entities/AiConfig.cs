using System;

namespace VietAITravel.Api.Entities;

public class AiConfig
{
    public Guid Id { get; set; }
    public string Provider { get; set; } = null!;
    public string ModelName { get; set; } = null!;
    public double Temperature { get; set; } = 0.7;
    public double TopP { get; set; } = 0.9;
    public int MaxTokens { get; set; } = 2048;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
