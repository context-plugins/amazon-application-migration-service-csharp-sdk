using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ListWavesRequestFilters
{
    /// <summary>
    /// Filter waves list by wave ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waveIDs")]
    public IReadOnlyList<string>? WaveIDs { get; init; }

    /// <summary>
    /// Filter waves list by archival status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isArchived")]
    public bool? IsArchived { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListWavesRequestFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WaveIDs.ValueEquals(other.WaveIDs)
            && IsArchived.ValueEquals(other.IsArchived)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WaveIDs);
        hash.AddValue(IsArchived);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
