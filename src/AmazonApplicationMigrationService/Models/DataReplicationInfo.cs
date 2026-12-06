using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record DataReplicationInfo
{
    /// <summary>
    /// Request to query data replication lag duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lagDuration")]
    public string? LagDuration { get; init; }

    /// <summary>
    /// Request to query the time when data replication will be complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("etaDateTime")]
    public string? EtaDateTime { get; init; }

    /// <summary>
    /// Request to query disks replicated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicatedDisks")]
    public IReadOnlyList<DataReplicationInfoReplicatedDisk>? ReplicatedDisks { get; init; }

    /// <summary>
    /// Request to query the data replication state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataReplicationState")]
    public string? DataReplicationState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataReplicationInitiation")]
    public DataReplicationInitiation? DataReplicationInitiation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataReplicationError")]
    public DataReplicationError? DataReplicationError { get; init; }

    /// <summary>
    /// Request to query data replication last snapshot time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSnapshotDateTime")]
    public string? LastSnapshotDateTime { get; init; }

    /// <summary>
    /// Replication server instance ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicatorId")]
    public string? ReplicatorId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataReplicationInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LagDuration.ValueEquals(other.LagDuration)
            && EtaDateTime.ValueEquals(other.EtaDateTime)
            && ReplicatedDisks.ValueEquals(other.ReplicatedDisks)
            && DataReplicationState.ValueEquals(other.DataReplicationState)
            && DataReplicationInitiation.ValueEquals(other.DataReplicationInitiation)
            && DataReplicationError.ValueEquals(other.DataReplicationError)
            && LastSnapshotDateTime.ValueEquals(other.LastSnapshotDateTime)
            && ReplicatorId.ValueEquals(other.ReplicatorId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LagDuration);
        hash.AddValue(EtaDateTime);
        hash.AddValue(ReplicatedDisks);
        hash.AddValue(DataReplicationState);
        hash.AddValue(DataReplicationInitiation);
        hash.AddValue(DataReplicationError);
        hash.AddValue(LastSnapshotDateTime);
        hash.AddValue(ReplicatorId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
