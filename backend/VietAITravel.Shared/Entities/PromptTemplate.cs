using System;

namespace VietAITravel.Api.Entities;

public class PromptTemplate
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string SystemPrompt { get; set; } = null!;
    public string UserPromptTemplate { get; set; } = null!;
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
