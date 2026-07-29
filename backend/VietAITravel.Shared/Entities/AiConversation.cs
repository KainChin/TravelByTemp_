using System;
using System.Collections.Generic;

namespace VietAITravel.Api.Entities;

public class AiConversation
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string Username { get; set; } = "Guest";
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }

    public User? User { get; set; }
    public ICollection<AiMessage> Messages { get; set; } = new List<AiMessage>();
    public AiEvaluation? Evaluation { get; set; }
}
