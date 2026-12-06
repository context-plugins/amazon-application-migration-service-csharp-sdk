using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record Job
{
    /// <summary>
    /// Job ID.
    /// </summary>
    [JsonPropertyName("jobID")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// the ARN of the specific Job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// Job type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Job initiated by field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initiatedBy")]
    public string? InitiatedBy { get; init; }

    /// <summary>
    /// Job creation time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public string? CreationDateTime { get; init; }

    /// <summary>
    /// Job end time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endDateTime")]
    public string? EndDateTime { get; init; }

    /// <summary>
    /// Job status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Servers participating in a specific Job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("participatingServers")]
    public IReadOnlyList<ParticipatingServer>? ParticipatingServers { get; init; }

    /// <summary>
    /// Tags associated with specific Job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Job? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && Arn.ValueEquals(other.Arn)
            && Type.ValueEquals(other.Type)
            && InitiatedBy.ValueEquals(other.InitiatedBy)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && Status.ValueEquals(other.Status)
            && ParticipatingServers.ValueEquals(other.ParticipatingServers)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(Arn);
        hash.AddValue(Type);
        hash.AddValue(InitiatedBy);
        hash.AddValue(CreationDateTime);
        hash.AddValue(EndDateTime);
        hash.AddValue(Status);
        hash.AddValue(ParticipatingServers);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
