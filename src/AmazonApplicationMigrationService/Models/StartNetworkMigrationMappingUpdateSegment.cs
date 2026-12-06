using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record StartNetworkMigrationMappingUpdateSegment
{
    /// <summary>
    /// The ID of the segment to update.
    /// </summary>
    [JsonPropertyName("segmentID")]
    public required string SegmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated target AWS account for the segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetAccount")]
    public string? TargetAccount { get; init; }

    /// <summary>
    /// The updated scope tags for the segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeTags")]
    public IReadOnlyDictionary<string, string>? ScopeTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartNetworkMigrationMappingUpdateSegment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SegmentId.ValueEquals(other.SegmentId)
            && TargetAccount.ValueEquals(other.TargetAccount)
            && ScopeTags.ValueEquals(other.ScopeTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SegmentId);
        hash.AddValue(TargetAccount);
        hash.AddValue(ScopeTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
