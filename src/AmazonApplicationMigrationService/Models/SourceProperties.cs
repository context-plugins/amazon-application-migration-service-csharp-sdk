using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record SourceProperties
{
    /// <summary>
    /// Source server last update date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedDateTime")]
    public string? LastUpdatedDateTime { get; init; }

    /// <summary>
    /// Source server recommended instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedInstanceType")]
    public string? RecommendedInstanceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identificationHints")]
    public IdentificationHints? IdentificationHints { get; init; }

    /// <summary>
    /// Source server network interfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkInterfaces")]
    public IReadOnlyList<NetworkInterface>? NetworkInterfaces { get; init; }

    /// <summary>
    /// Source Server disks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disks")]
    public IReadOnlyList<Disk>? Disks { get; init; }

    /// <summary>
    /// Source Server CPUs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpus")]
    public IReadOnlyList<Cpu>? Cpus { get; init; }

    /// <summary>
    /// Source server RAM in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ramBytes")]
    public int? RamBytes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("os")]
    public Os? Os { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LastUpdatedDateTime.ValueEquals(other.LastUpdatedDateTime)
            && RecommendedInstanceType.ValueEquals(other.RecommendedInstanceType)
            && IdentificationHints.ValueEquals(other.IdentificationHints)
            && NetworkInterfaces.ValueEquals(other.NetworkInterfaces)
            && Disks.ValueEquals(other.Disks)
            && Cpus.ValueEquals(other.Cpus)
            && RamBytes.ValueEquals(other.RamBytes)
            && Os.ValueEquals(other.Os)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LastUpdatedDateTime);
        hash.AddValue(RecommendedInstanceType);
        hash.AddValue(IdentificationHints);
        hash.AddValue(NetworkInterfaces);
        hash.AddValue(Disks);
        hash.AddValue(Cpus);
        hash.AddValue(RamBytes);
        hash.AddValue(Os);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
