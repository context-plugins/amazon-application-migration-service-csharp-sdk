using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record DataReplicationInitiation
{
    /// <summary>
    /// Request to query data initiation start date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startDateTime")]
    public string? StartDateTime { get; init; }

    /// <summary>
    /// Request to query next data initiation date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextAttemptDateTime")]
    public string? NextAttemptDateTime { get; init; }

    /// <summary>
    /// Request to query data initiation steps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("steps")]
    public IReadOnlyList<DataReplicationInitiationStep>? Steps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataReplicationInitiation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartDateTime.ValueEquals(other.StartDateTime)
            && NextAttemptDateTime.ValueEquals(other.NextAttemptDateTime)
            && Steps.ValueEquals(other.Steps)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartDateTime);
        hash.AddValue(NextAttemptDateTime);
        hash.AddValue(Steps);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
