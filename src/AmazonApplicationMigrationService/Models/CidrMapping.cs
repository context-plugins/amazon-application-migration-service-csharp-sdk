using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record CidrMapping
{
    /// <summary>
    /// The original CIDR range in the source network.
    /// </summary>
    [JsonPropertyName("originalCidr")]
    public required string OriginalCidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated CIDR range to use in the target network.
    /// </summary>
    [JsonPropertyName("updatedCidr")]
    public required string UpdatedCidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
