using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ListNetworkMigrationMapperSegmentConstructsFilters
{
    /// <summary>
    /// A list of construct IDs to filter by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("constructIDs")]
    public IReadOnlyList<string>? ConstructIDs { get; init; }

    /// <summary>
    /// A list of construct types to filter by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("constructTypes")]
    public IReadOnlyList<string>? ConstructTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListNetworkMigrationMapperSegmentConstructsFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConstructIDs.ValueEquals(other.ConstructIDs)
            && ConstructTypes.ValueEquals(other.ConstructTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConstructIDs);
        hash.AddValue(ConstructTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
