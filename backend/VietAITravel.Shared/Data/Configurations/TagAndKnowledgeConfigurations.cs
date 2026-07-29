using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VietAITravel.Api.Entities;

namespace VietAITravel.Api.Data.Configurations;

public class DestinationTagConfiguration : IEntityTypeConfiguration<DestinationTag>
{
    public void Configure(EntityTypeBuilder<DestinationTag> builder)
    {
        builder.ToTable("destination_tags");
        builder.HasKey(x => new { x.DestinationId, x.TagId });
        builder.Property(x => x.DestinationId).HasColumnName("destination_id");
        builder.Property(x => x.TagId).HasColumnName("tag_id");

        builder.HasOne(x => x.Destination)
            .WithMany()
            .HasForeignKey(x => x.DestinationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Tag)
            .WithMany()
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ArticleTagConfiguration : IEntityTypeConfiguration<ArticleTag>
{
    public void Configure(EntityTypeBuilder<ArticleTag> builder)
    {
        builder.ToTable("article_tags");
        builder.HasKey(x => new { x.ArticleId, x.TagId });
        builder.Property(x => x.ArticleId).HasColumnName("article_id");
        builder.Property(x => x.TagId).HasColumnName("tag_id");

        builder.HasOne(x => x.Article)
            .WithMany()
            .HasForeignKey(x => x.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Tag)
            .WithMany()
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class KnowledgeDocumentConfiguration : IEntityTypeConfiguration<KnowledgeDocument>
{
    public void Configure(EntityTypeBuilder<KnowledgeDocument> builder)
    {
        builder.ToTable("knowledge_documents");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(150);
        builder.Property(x => x.FileName).HasColumnName("file_name").HasMaxLength(250);
        builder.Property(x => x.FilePath).HasColumnName("file_path").HasMaxLength(500);
        builder.Property(x => x.FileSize).HasColumnName("file_size");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(50);
        builder.Property(x => x.ErrorMessage).HasColumnName("error_message");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.IndexedAt).HasColumnName("indexed_at");
    }
}

public class KnowledgeChunkConfiguration : IEntityTypeConfiguration<KnowledgeChunk>
{
    public void Configure(EntityTypeBuilder<KnowledgeChunk> builder)
    {
        builder.ToTable("knowledge_chunks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.DocumentId).HasColumnName("document_id");
        builder.Property(x => x.Content).HasColumnName("content");
        builder.Property(x => x.ChunkIndex).HasColumnName("chunk_index");
        builder.Property(x => x.Embedding).HasColumnName("embedding").HasColumnType("vector(384)");

        builder.HasOne(x => x.Document)
            .WithMany(d => d.Chunks)
            .HasForeignKey(x => x.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
