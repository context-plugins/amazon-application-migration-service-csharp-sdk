using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record TerminateTargetInstancesRequest
{
    /// <summary>
    /// Terminate Target instance by Source Server IDs.
    /// </summary>
    [JsonPropertyName("sourceServerIDs")]
    public required IReadOnlyList<string> SourceServerIDs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Terminate Target instance by Tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Terminate Target instance by Account ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountID")]
    public string? AccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TerminateTargetInstancesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceServerIDs.ValueEquals(other.SourceServerIDs)
            && Tags.ValueEquals(other.Tags)
            && AccountId.ValueEquals(other.AccountId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceServerIDs);
        hash.AddValue(Tags);
        hash.AddValue(AccountId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
