using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ApplicationAggregatedStatus
{
    /// <summary>
    /// Application aggregated status last update dateTime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdateDateTime")]
    public string? LastUpdateDateTime { get; init; }

    /// <summary>
    /// Application aggregated status health status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthStatus")]
    public string? HealthStatus { get; init; }

    /// <summary>
    /// Application aggregated status progress status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressStatus")]
    public string? ProgressStatus { get; init; }

    /// <summary>
    /// Application aggregated status total source servers amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalSourceServers")]
    public int? TotalSourceServers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
