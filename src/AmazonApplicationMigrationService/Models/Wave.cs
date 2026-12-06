using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record Wave
{
    /// <summary>
    /// Wave ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waveID")]
    public string? WaveId { get; init; }

    /// <summary>
    /// Wave ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// Wave name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Wave description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Wave archival status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isArchived")]
    public bool? IsArchived { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waveAggregatedStatus")]
    public WaveAggregatedStatus? WaveAggregatedStatus { get; init; }

    /// <summary>
    /// Wave creation dateTime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public string? CreationDateTime { get; init; }

    /// <summary>
    /// Wave last modified dateTime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDateTime")]
    public string? LastModifiedDateTime { get; init; }

    /// <summary>
    /// Wave tags.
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

    public virtual bool Equals(Wave? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WaveId.ValueEquals(other.WaveId)
            && Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && IsArchived.ValueEquals(other.IsArchived)
            && WaveAggregatedStatus.ValueEquals(other.WaveAggregatedStatus)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && LastModifiedDateTime.ValueEquals(other.LastModifiedDateTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WaveId);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(IsArchived);
        hash.AddValue(WaveAggregatedStatus);
        hash.AddValue(CreationDateTime);
        hash.AddValue(LastModifiedDateTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
