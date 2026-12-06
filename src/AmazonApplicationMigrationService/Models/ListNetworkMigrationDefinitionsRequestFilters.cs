using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ListNetworkMigrationDefinitionsRequestFilters
{
    /// <summary>
    /// A list of definition IDs to filter by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkMigrationDefinitionIDs")]
    public IReadOnlyList<string>? NetworkMigrationDefinitionIDs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListNetworkMigrationDefinitionsRequestFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkMigrationDefinitionIDs.ValueEquals(other.NetworkMigrationDefinitionIDs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkMigrationDefinitionIDs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
