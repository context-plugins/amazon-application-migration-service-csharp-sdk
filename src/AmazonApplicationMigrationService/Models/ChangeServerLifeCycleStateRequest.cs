using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ChangeServerLifeCycleStateRequest
{
    /// <summary>
    /// The request to change the source server migration lifecycle state by source server ID.
    /// </summary>
    [JsonPropertyName("sourceServerID")]
    public required string SourceServerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("lifeCycle")]
    public required ChangeServerLifeCycleStateSourceServerLifecycle LifeCycle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The request to change the source server migration account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountID")]
    public string? AccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
