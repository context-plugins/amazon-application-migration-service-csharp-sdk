using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record DataReplicationInfoReplicatedDisk
{
    /// <summary>
    /// Request to query device name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceName")]
    public string? DeviceName { get; init; }

    /// <summary>
    /// Request to query total amount of data replicated in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalStorageBytes")]
    public int? TotalStorageBytes { get; init; }

    /// <summary>
    /// Request to query amount of data replicated in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicatedStorageBytes")]
    public int? ReplicatedStorageBytes { get; init; }

    /// <summary>
    /// Request to query amount of data rescanned in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rescannedStorageBytes")]
    public int? RescannedStorageBytes { get; init; }

    /// <summary>
    /// Request to query data replication backlog size in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backloggedStorageBytes")]
    public int? BackloggedStorageBytes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
