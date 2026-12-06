using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record LaunchedInstance
{
    /// <summary>
    /// Launched instance EC2 ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2InstanceID")]
    public string? Ec2InstanceId { get; init; }

    /// <summary>
    /// Launched instance Job ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobID")]
    public string? JobId { get; init; }

    /// <summary>
    /// Launched instance first boot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstBoot")]
    public string? FirstBoot { get; init; }

    /// <summary>
    /// Launched instance last known checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastKnownChecks")]
    public IReadOnlyList<LastKnownCheck>? LastKnownChecks { get; init; }

    /// <summary>
    /// Launched instance last known FSx checks status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastKnownFsxChecksStatus")]
    public string? LastKnownFsxChecksStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LaunchedInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ec2InstanceId.ValueEquals(other.Ec2InstanceId)
            && JobId.ValueEquals(other.JobId)
            && FirstBoot.ValueEquals(other.FirstBoot)
            && LastKnownChecks.ValueEquals(other.LastKnownChecks)
            && LastKnownFsxChecksStatus.ValueEquals(other.LastKnownFsxChecksStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ec2InstanceId);
        hash.AddValue(JobId);
        hash.AddValue(FirstBoot);
        hash.AddValue(LastKnownChecks);
        hash.AddValue(LastKnownFsxChecksStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
