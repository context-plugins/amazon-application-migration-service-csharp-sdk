using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ImportErrorData
{
    /// <summary>
    /// Import error data source server ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceServerID")]
    public string? SourceServerId { get; init; }

    /// <summary>
    /// Import error data application ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationID")]
    public string? ApplicationId { get; init; }

    /// <summary>
    /// Import error data wave id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waveID")]
    public string? WaveId { get; init; }

    /// <summary>
    /// Import error data ec2 LaunchTemplate ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2LaunchTemplateID")]
    public string? Ec2LaunchTemplateId { get; init; }

    /// <summary>
    /// Import error data row number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rowNumber")]
    public int? RowNumber { get; init; }

    /// <summary>
    /// Import error data raw error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rawError")]
    public string? RawError { get; init; }

    /// <summary>
    /// Import error data source account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountID")]
    public string? AccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
