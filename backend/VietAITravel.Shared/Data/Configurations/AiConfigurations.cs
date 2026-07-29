using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VietAITravel.Api.Entities;

namespace VietAITravel.Api.Data.Configurations;

public class AiConfigConfiguration : IEntityTypeConfiguration<AiConfig>
{
    public void Configure(EntityTypeBuilder<AiConfig> builder)
    {
        builder.ToTable("ai_configs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Provider).HasColumnName("provider").HasMaxLength(50);
        builder.Property(x => x.ModelName).HasColumnName("model_name").HasMaxLength(100);
        builder.Property(x => x.Temperature).HasColumnName("temperature");
        builder.Property(x => x.TopP).HasColumnName("top_p");
        builder.Property(x => x.MaxTokens).HasColumnName("max_tokens");
        builder.Property(x => x.IsActive).HasColumnName("is_active");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
    }
}

public class PromptTemplateConfiguration : IEntityTypeConfiguration<PromptTemplate>
{
    public void Configure(EntityTypeBuilder<PromptTemplate> builder)
    {
        builder.ToTable("prompt_templates");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(100);
        builder.Property(x => x.SystemPrompt).HasColumnName("system_prompt");
        builder.Property(x => x.UserPromptTemplate).HasColumnName("user_prompt_template");
        builder.Property(x => x.Version).HasColumnName("version");
        builder.Property(x => x.IsActive).HasColumnName("is_active");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
    }
}

public class AiConversationConfiguration : IEntityTypeConfiguration<AiConversation>
{
    public void Configure(EntityTypeBuilder<AiConversation> builder)
    {
        builder.ToTable("ai_conversations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.UserId).HasColumnName("user_id");
        builder.Property(x => x.Username).HasColumnName("username").HasMaxLength(100);
        builder.Property(x => x.IpAddress).HasColumnName("ip_address").HasMaxLength(45);
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class AiMessageConfiguration : IEntityTypeConfiguration<AiMessage>
{
    public void Configure(EntityTypeBuilder<AiMessage> builder)
    {
        builder.ToTable("ai_messages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.ConversationId).HasColumnName("conversation_id");
        builder.Property(x => x.Role).HasColumnName("role").HasMaxLength(50);
        builder.Property(x => x.Content).HasColumnName("content");
        builder.Property(x => x.TokenCount).HasColumnName("token_count");
        builder.Property(x => x.ResponseTimeMs).HasColumnName("response_time_ms");
        builder.Property(x => x.ModelName).HasColumnName("model_name").HasMaxLength(100);
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");

        builder.HasOne(x => x.Conversation)
            .WithMany(c => c.Messages)
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AiEvaluationConfiguration : IEntityTypeConfiguration<AiEvaluation>
{
    public void Configure(EntityTypeBuilder<AiEvaluation> builder)
    {
        builder.ToTable("ai_evaluations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.ConversationId).HasColumnName("conversation_id");
        builder.Property(x => x.Rating).HasColumnName("rating");
        builder.Property(x => x.FeedbackText).HasColumnName("feedback_text").HasMaxLength(500);
        builder.Property(x => x.AccuracyScore).HasColumnName("accuracy_score");
        builder.Property(x => x.EvaluatedAt).HasColumnName("evaluated_at");

        builder.HasOne(x => x.Conversation)
            .WithOne(c => c.Evaluation)
            .HasForeignKey<AiEvaluation>(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
