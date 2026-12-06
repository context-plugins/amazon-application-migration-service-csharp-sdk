using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ReplicationConfigurationReplicatedDisk
{
    /// <summary>
    /// Replication Configuration replicated disk device name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceName")]
    public string? DeviceName { get; init; }

    /// <summary>
    /// Replication Configuration replicated disk boot disk.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isBootDisk")]
    public bool? IsBootDisk { get; init; }

    /// <summary>
    /// Replication Configuration replicated disk staging disk type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stagingDiskType")]
    public string? StagingDiskType { get; init; }

    /// <summary>
    /// Replication Configuration replicated disk IOPs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// Replication Configuration replicated disk throughput.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("throughput")]
    public int? Throughput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
