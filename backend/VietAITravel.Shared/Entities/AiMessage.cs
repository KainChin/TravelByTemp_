using System;

namespace VietAITravel.Api.Entities;

public class AiMessage
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public string Role { get; set; } = null!; // User, Assistant, System
    public string Content { get; set; } = null!;
    public int TokenCount { get; set; }
    public long ResponseTimeMs { get; set; }
    public string? ModelName { get; set; }
    public DateTime CreatedAt { get; set; }

    public AiConversation Conversation { get; set; } = null!;
}
