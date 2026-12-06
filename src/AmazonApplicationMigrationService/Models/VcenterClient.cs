using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record VcenterClient
{
    /// <summary>
    /// ID of vCenter client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vcenterClientID")]
    public string? VcenterClientId { get; init; }

    /// <summary>
    /// Arn of vCenter client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// Hostname of vCenter client .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    /// <summary>
    /// Vcenter UUID of vCenter client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vcenterUUID")]
    public string? VcenterUuid { get; init; }

    /// <summary>
    /// Datacenter name of vCenter client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datacenterName")]
    public string? DatacenterName { get; init; }

    /// <summary>
    /// Last seen time of vCenter client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSeenDatetime")]
    public string? LastSeenDatetime { get; init; }

    /// <summary>
    /// Tags for Source Server of vCenter client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceServerTags")]
    public IReadOnlyDictionary<string, string>? SourceServerTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Tags for vCenter client.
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

    public virtual bool Equals(VcenterClient? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VcenterClientId.ValueEquals(other.VcenterClientId)
            && Arn.ValueEquals(other.Arn)
            && Hostname.ValueEquals(other.Hostname)
            && VcenterUuid.ValueEquals(other.VcenterUuid)
            && DatacenterName.ValueEquals(other.DatacenterName)
            && LastSeenDatetime.ValueEquals(other.LastSeenDatetime)
            && SourceServerTags.ValueEquals(other.SourceServerTags)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VcenterClientId);
        hash.AddValue(Arn);
        hash.AddValue(Hostname);
        hash.AddValue(VcenterUuid);
        hash.AddValue(DatacenterName);
        hash.AddValue(LastSeenDatetime);
        hash.AddValue(SourceServerTags);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
