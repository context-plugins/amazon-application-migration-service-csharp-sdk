using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record WaveAggregatedStatus
{
    /// <summary>
    /// Wave aggregated status last update dateTime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdateDateTime")]
    public string? LastUpdateDateTime { get; init; }

    /// <summary>
    /// DateTime marking when the first source server in the wave started replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationStartedDateTime")]
    public string? ReplicationStartedDateTime { get; init; }

    /// <summary>
    /// Wave aggregated status health status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthStatus")]
    public string? HealthStatus { get; init; }

    /// <summary>
    /// Wave aggregated status progress status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressStatus")]
    public string? ProgressStatus { get; init; }

    /// <summary>
    /// Wave aggregated status total applications amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalApplications")]
    public int? TotalApplications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
