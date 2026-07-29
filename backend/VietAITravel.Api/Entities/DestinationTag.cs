using System;

namespace VietAITravel.Api.Entities;

public class DestinationTag
{
    public Guid DestinationId { get; set; }
    public Guid TagId { get; set; }

    public Destination Destination { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}
