using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record JobLogEventData
{
    /// <summary>
    /// Job Event Source Server ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceServerID")]
    public string? SourceServerId { get; init; }

    /// <summary>
    /// Job Event conversion Server ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conversionServerID")]
    public string? ConversionServerId { get; init; }

    /// <summary>
    /// Job Event Target instance ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetInstanceID")]
    public string? TargetInstanceId { get; init; }

    /// <summary>
    /// Job error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rawError")]
    public string? RawError { get; init; }

    /// <summary>
    /// Retries for this operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attemptCount")]
    public int? AttemptCount { get; init; }

    /// <summary>
    /// The maximum number of retries that will be attempted if this operation failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAttemptsCount")]
    public int? MaxAttemptsCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
