using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationGetNetworkMigrationMapperSegmentConstructRequest
{
    /// <summary>
    /// The unique identifier of the network migration definition.
    /// </summary>
    [JsonPropertyName("networkMigrationDefinitionID")]
    public required string NetworkMigrationDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the network migration execution.
    /// </summary>
    [JsonPropertyName("networkMigrationExecutionID")]
    public required string NetworkMigrationExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the mapper segment.
    /// </summary>
    [JsonPropertyName("segmentID")]
    public required string SegmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the construct within the segment.
    /// </summary>
    [JsonPropertyName("constructID")]
    public required string ConstructId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
