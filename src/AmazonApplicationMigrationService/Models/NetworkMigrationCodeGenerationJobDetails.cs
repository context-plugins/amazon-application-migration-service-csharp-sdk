using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationCodeGenerationJobDetails
{
    /// <summary>
    /// The unique identifier of the code generation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobID")]
    public string? JobId { get; init; }

    /// <summary>
    /// The unique identifier of the network migration execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkMigrationExecutionID")]
    public string? NetworkMigrationExecutionId { get; init; }

    /// <summary>
    /// The unique identifier of the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkMigrationDefinitionID")]
    public string? NetworkMigrationDefinitionId { get; init; }

    /// <summary>
    /// The timestamp when the job was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the job completed or failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endedAt")]
    public string? EndedAt { get; init; }

    /// <summary>
    /// The current status of the code generation job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Detailed status information about the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusDetails")]
    public string? StatusDetails { get; init; }

    /// <summary>
    /// A map of output format types to their status details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeGenerationOutputFormatStatusDetailsMap")]
    public IReadOnlyDictionary<string, CodeGenerationOutputFormatStatusDetails>? CodeGenerationOutputFormatStatusDetailsMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkMigrationCodeGenerationJobDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && NetworkMigrationExecutionId.ValueEquals(other.NetworkMigrationExecutionId)
            && NetworkMigrationDefinitionId.ValueEquals(other.NetworkMigrationDefinitionId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && Status.ValueEquals(other.Status)
            && StatusDetails.ValueEquals(other.StatusDetails)
            && CodeGenerationOutputFormatStatusDetailsMap.ValueEquals(other.CodeGenerationOutputFormatStatusDetailsMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(NetworkMigrationExecutionId);
        hash.AddValue(NetworkMigrationDefinitionId);
        hash.AddValue(CreatedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(Status);
        hash.AddValue(StatusDetails);
        hash.AddValue(CodeGenerationOutputFormatStatusDetailsMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
