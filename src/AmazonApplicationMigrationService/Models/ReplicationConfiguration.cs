using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ReplicationConfiguration
{
    /// <summary>
    /// Replication Configuration Source Server ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceServerID")]
    public string? SourceServerId { get; init; }

    /// <summary>
    /// Replication Configuration name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Replication Configuration Staging Area subnet ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stagingAreaSubnetId")]
    public string? StagingAreaSubnetId { get; init; }

    /// <summary>
    /// Replication Configuration associate default Application Migration Service Security Group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("associateDefaultSecurityGroup")]
    public bool? AssociateDefaultSecurityGroup { get; init; }

    /// <summary>
    /// Replication Configuration Replication Server Security Group IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationServersSecurityGroupsIDs")]
    public IReadOnlyList<string>? ReplicationServersSecurityGroupsIDs { get; init; }

    /// <summary>
    /// Replication Configuration Replication Server instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationServerInstanceType")]
    public string? ReplicationServerInstanceType { get; init; }

    /// <summary>
    /// Replication Configuration use Dedicated Replication Server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useDedicatedReplicationServer")]
    public bool? UseDedicatedReplicationServer { get; init; }

    /// <summary>
    /// Replication Configuration use default large Staging Disks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultLargeStagingDiskType")]
    public string? DefaultLargeStagingDiskType { get; init; }

    /// <summary>
    /// Replication Configuration replicated disks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicatedDisks")]
    public IReadOnlyList<ReplicationConfigurationReplicatedDisk>? ReplicatedDisks { get; init; }

    /// <summary>
    /// Replication Configuration EBS encryption.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ebsEncryption")]
    public string? EbsEncryption { get; init; }

    /// <summary>
    /// Replication Configuration EBS encryption key ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ebsEncryptionKeyArn")]
    public string? EbsEncryptionKeyArn { get; init; }

    /// <summary>
    /// Replication Configuration set bandwidth throttling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bandwidthThrottling")]
    public int? BandwidthThrottling { get; init; }

    /// <summary>
    /// Replication Configuration data plane routing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataPlaneRouting")]
    public string? DataPlaneRouting { get; init; }

    /// <summary>
    /// Replication Configuration create Public IP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createPublicIP")]
    public bool? CreatePublicIp { get; init; }

    /// <summary>
    /// Replication Configuration Staging Area tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stagingAreaTags")]
    public IReadOnlyDictionary<string, string>? StagingAreaTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Replication Configuration use Fips Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useFipsEndpoint")]
    public bool? UseFipsEndpoint { get; init; }

    /// <summary>
    /// Replication Configuration internet protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("internetProtocol")]
    public string? InternetProtocol { get; init; }

    /// <summary>
    /// Replication Configuration store snapshot on local zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storeSnapshotOnLocalZone")]
    public bool? StoreSnapshotOnLocalZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfiguration")]
    public StorageConfiguration? StorageConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceServerId.ValueEquals(other.SourceServerId)
            && Name.ValueEquals(other.Name)
            && StagingAreaSubnetId.ValueEquals(other.StagingAreaSubnetId)
            && AssociateDefaultSecurityGroup.ValueEquals(other.AssociateDefaultSecurityGroup)
            && ReplicationServersSecurityGroupsIDs.ValueEquals(other.ReplicationServersSecurityGroupsIDs)
            && ReplicationServerInstanceType.ValueEquals(other.ReplicationServerInstanceType)
            && UseDedicatedReplicationServer.ValueEquals(other.UseDedicatedReplicationServer)
            && DefaultLargeStagingDiskType.ValueEquals(other.DefaultLargeStagingDiskType)
            && ReplicatedDisks.ValueEquals(other.ReplicatedDisks)
            && EbsEncryption.ValueEquals(other.EbsEncryption)
            && EbsEncryptionKeyArn.ValueEquals(other.EbsEncryptionKeyArn)
            && BandwidthThrottling.ValueEquals(other.BandwidthThrottling)
            && DataPlaneRouting.ValueEquals(other.DataPlaneRouting)
            && CreatePublicIp.ValueEquals(other.CreatePublicIp)
            && StagingAreaTags.ValueEquals(other.StagingAreaTags)
            && UseFipsEndpoint.ValueEquals(other.UseFipsEndpoint)
            && InternetProtocol.ValueEquals(other.InternetProtocol)
            && StoreSnapshotOnLocalZone.ValueEquals(other.StoreSnapshotOnLocalZone)
            && StorageConfiguration.ValueEquals(other.StorageConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceServerId);
        hash.AddValue(Name);
        hash.AddValue(StagingAreaSubnetId);
        hash.AddValue(AssociateDefaultSecurityGroup);
        hash.AddValue(ReplicationServersSecurityGroupsIDs);
        hash.AddValue(ReplicationServerInstanceType);
        hash.AddValue(UseDedicatedReplicationServer);
        hash.AddValue(DefaultLargeStagingDiskType);
        hash.AddValue(ReplicatedDisks);
        hash.AddValue(EbsEncryption);
        hash.AddValue(EbsEncryptionKeyArn);
        hash.AddValue(BandwidthThrottling);
        hash.AddValue(DataPlaneRouting);
        hash.AddValue(CreatePublicIp);
        hash.AddValue(StagingAreaTags);
        hash.AddValue(UseFipsEndpoint);
        hash.AddValue(InternetProtocol);
        hash.AddValue(StoreSnapshotOnLocalZone);
        hash.AddValue(StorageConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
