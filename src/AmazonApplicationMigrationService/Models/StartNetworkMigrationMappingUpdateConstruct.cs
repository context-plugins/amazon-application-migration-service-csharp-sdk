using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record StartNetworkMigrationMappingUpdateConstruct
{
    /// <summary>
    /// The ID of the segment containing the construct.
    /// </summary>
    [JsonPropertyName("segmentID")]
    public required string SegmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the construct to update.
    /// </summary>
    [JsonPropertyName("constructID")]
    public required string ConstructId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the construct.
    /// </summary>
    [JsonPropertyName("constructType")]
    public required string ConstructType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operation")]
    public OperationUnion? Operation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
