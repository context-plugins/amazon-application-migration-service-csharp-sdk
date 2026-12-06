using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record DescribeSourceServersRequestFilters
{
    /// <summary>
    /// Request to filter Source Servers list by Source Server ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceServerIDs")]
    public IReadOnlyList<string>? SourceServerIDs { get; init; }

    /// <summary>
    /// Request to filter Source Servers list by archived.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isArchived")]
    public bool? IsArchived { get; init; }

    /// <summary>
    /// Request to filter Source Servers list by replication type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationTypes")]
    public IReadOnlyList<string>? ReplicationTypes { get; init; }

    /// <summary>
    /// Request to filter Source Servers list by life cycle states.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifeCycleStates")]
    public IReadOnlyList<string>? LifeCycleStates { get; init; }

    /// <summary>
    /// Request to filter Source Servers list by application IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationIDs")]
    public IReadOnlyList<string>? ApplicationIDs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeSourceServersRequestFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceServerIDs.ValueEquals(other.SourceServerIDs)
            && IsArchived.ValueEquals(other.IsArchived)
            && ReplicationTypes.ValueEquals(other.ReplicationTypes)
            && LifeCycleStates.ValueEquals(other.LifeCycleStates)
            && ApplicationIDs.ValueEquals(other.ApplicationIDs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceServerIDs);
        hash.AddValue(IsArchived);
        hash.AddValue(ReplicationTypes);
        hash.AddValue(LifeCycleStates);
        hash.AddValue(ApplicationIDs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
