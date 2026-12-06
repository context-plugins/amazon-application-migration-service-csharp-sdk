using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ListNetworkMigrationExecutionRequestFilters
{
    /// <summary>
    /// A list of execution IDs to filter by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkMigrationExecutionIDs")]
    public IReadOnlyList<string>? NetworkMigrationExecutionIDs { get; init; }

    /// <summary>
    /// A list of execution statuses to filter by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkMigrationExecutionStatuses")]
    public IReadOnlyList<string>? NetworkMigrationExecutionStatuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListNetworkMigrationExecutionRequestFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkMigrationExecutionIDs.ValueEquals(other.NetworkMigrationExecutionIDs)
            && NetworkMigrationExecutionStatuses.ValueEquals(other.NetworkMigrationExecutionStatuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkMigrationExecutionIDs);
        hash.AddValue(NetworkMigrationExecutionStatuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
