using System;
using System.Collections.Generic;

namespace VietAITravel.Api.Entities;

public class KnowledgeDocument
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public string FilePath { get; set; } = null!;
    public long FileSize { get; set; }
    public string Status { get; set; } = "Uploaded"; // Uploaded, Chunking, Indexed, Error
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? IndexedAt { get; set; }

    public ICollection<KnowledgeChunk> Chunks { get; set; } = new List<KnowledgeChunk>();
}
