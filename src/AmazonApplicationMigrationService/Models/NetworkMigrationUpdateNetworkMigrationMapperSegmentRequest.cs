using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationUpdateNetworkMigrationMapperSegmentRequest
{
    /// <summary>
    /// The unique identifier of the network migration definition.
    /// </summary>
    [JsonPropertyName("networkMigrationDefinitionID")]
    public required string NetworkMigrationDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the network migration execution.
    /// </summary>
    [JsonPropertyName("networkMigrationExecutionID")]
    public required string NetworkMigrationExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the segment to update.
    /// </summary>
    [JsonPropertyName("segmentID")]
    public required string SegmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(NetworkMigrationUpdateNetworkMigrationMapperSegmentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkMigrationDefinitionId.ValueEquals(other.NetworkMigrationDefinitionId)
            && NetworkMigrationExecutionId.ValueEquals(other.NetworkMigrationExecutionId)
            && SegmentId.ValueEquals(other.SegmentId)
            && ScopeTags.ValueEquals(other.ScopeTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkMigrationDefinitionId);
        hash.AddValue(NetworkMigrationExecutionId);
        hash.AddValue(SegmentId);
        hash.AddValue(ScopeTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
