using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ListApplicationsRequestFilters
{
    /// <summary>
    /// Filter applications list by application ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationIDs")]
    public IReadOnlyList<string>? ApplicationIDs { get; init; }

    /// <summary>
    /// Filter applications list by archival status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isArchived")]
    public bool? IsArchived { get; init; }

    /// <summary>
    /// Filter applications list by wave ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waveIDs")]
    public IReadOnlyList<string>? WaveIDs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListApplicationsRequestFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationIDs.ValueEquals(other.ApplicationIDs)
            && IsArchived.ValueEquals(other.IsArchived)
            && WaveIDs.ValueEquals(other.WaveIDs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationIDs);
        hash.AddValue(IsArchived);
        hash.AddValue(WaveIDs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
