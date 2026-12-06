using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationListNetworkMigrationMapperSegmentConstructsRequest
{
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
    /// The unique identifier of the network migration definition.
    /// </summary>
    [JsonPropertyName("networkMigrationDefinitionID")]
    public required string NetworkMigrationDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the segment to list constructs for.
    /// </summary>
    [JsonPropertyName("segmentID")]
    public required string SegmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public ListNetworkMigrationMapperSegmentConstructsFilters? Filters { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
