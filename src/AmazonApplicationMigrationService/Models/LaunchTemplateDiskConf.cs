using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record LaunchTemplateDiskConf
{
    /// <summary>
    /// Launch template disk volume type configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeType")]
    public string? VolumeType { get; init; }

    /// <summary>
    /// Launch template disk iops configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// Launch template disk throughput configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("throughput")]
    public int? Throughput { get; init; }

    /// <summary>
    /// Launch template disk volume initialization rate configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeInitializationRate")]
    public int? VolumeInitializationRate { get; init; }

    /// <summary>
    /// Launch template disk delete on termination configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteOnTermination")]
    public bool? DeleteOnTermination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
