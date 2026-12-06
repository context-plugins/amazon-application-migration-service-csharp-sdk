using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record LifeCycle
{
    /// <summary>
    /// Lifecycle added to service date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addedToServiceDateTime")]
    public string? AddedToServiceDateTime { get; init; }

    /// <summary>
    /// Lifecycle replication initiation date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstByteDateTime")]
    public string? FirstByteDateTime { get; init; }

    /// <summary>
    /// Lifecycle elapsed time and duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("elapsedReplicationDuration")]
    public string? ElapsedReplicationDuration { get; init; }

    /// <summary>
    /// Lifecycle last seen date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSeenByServiceDateTime")]
    public string? LastSeenByServiceDateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTest")]
    public LifeCycleLastTest? LastTest { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastCutover")]
    public LifeCycleLastCutover? LastCutover { get; init; }

    /// <summary>
    /// Lifecycle state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public string? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
