using System;

namespace VietAITravel.Api.Entities;

public class ArticleTag
{
    public Guid ArticleId { get; set; }
    public Guid TagId { get; set; }

    public ContentArticle Article { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}
