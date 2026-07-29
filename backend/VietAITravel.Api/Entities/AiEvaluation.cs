using System;

namespace VietAITravel.Api.Entities;

public class AiEvaluation
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public int Rating { get; set; } // 1-5 stars
    public string? FeedbackText { get; set; }
    public double? AccuracyScore { get; set; } // computed metric 0.0 - 1.0
    public DateTime EvaluatedAt { get; set; }

    public AiConversation Conversation { get; set; } = null!;
}
