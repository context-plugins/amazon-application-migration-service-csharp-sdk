using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record JobPostLaunchActionsLaunchStatus
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssmDocument")]
    public SsmDocument? SsmDocument { get; init; }

    /// <summary>
    /// AWS Systems Manager Document type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssmDocumentType")]
    public string? SsmDocumentType { get; init; }

    /// <summary>
    /// AWS Systems Manager Document's execution ID of the Job Post Launch Actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionID")]
    public string? ExecutionId { get; init; }

    /// <summary>
    /// AWS Systems Manager Document's execution status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionStatus")]
    public string? ExecutionStatus { get; init; }

    /// <summary>
    /// AWS Systems Manager Document's failure reason.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
