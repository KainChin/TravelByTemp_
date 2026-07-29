using System;

namespace VietAITravel.Api.Entities;

public class KnowledgeChunk
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public string Content { get; set; } = null!;
    public int ChunkIndex { get; set; }
    public float[]? Embedding { get; set; }

    public KnowledgeDocument Document { get; set; } = null!;
}
