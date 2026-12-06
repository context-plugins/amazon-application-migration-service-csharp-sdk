using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record UpdateReplicationConfigurationRequest
{
    /// <summary>
    /// Update replication configuration Source Server ID request.
    /// </summary>
    [JsonPropertyName("sourceServerID")]
    public required string SourceServerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Update replication configuration name request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Update replication configuration Staging Area subnet request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stagingAreaSubnetId")]
    public string? StagingAreaSubnetId { get; init; }

    /// <summary>
    /// Update replication configuration associate default Application Migration Service Security group request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("associateDefaultSecurityGroup")]
    public bool? AssociateDefaultSecurityGroup { get; init; }

    /// <summary>
    /// Update replication configuration Replication Server Security Groups IDs request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationServersSecurityGroupsIDs")]
    public IReadOnlyList<string>? ReplicationServersSecurityGroupsIDs { get; init; }

    /// <summary>
    /// Update replication configuration Replication Server instance type request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationServerInstanceType")]
    public string? ReplicationServerInstanceType { get; init; }

    /// <summary>
    /// Update replication configuration use dedicated Replication Server request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useDedicatedReplicationServer")]
    public bool? UseDedicatedReplicationServer { get; init; }

    /// <summary>
    /// Update replication configuration use default large Staging Disk type request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultLargeStagingDiskType")]
    public string? DefaultLargeStagingDiskType { get; init; }

    /// <summary>
    /// Update replication configuration replicated disks request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicatedDisks")]
    public IReadOnlyList<ReplicationConfigurationReplicatedDisk>? ReplicatedDisks { get; init; }

    /// <summary>
    /// Update replication configuration EBS encryption request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ebsEncryption")]
    public string? EbsEncryption { get; init; }

    /// <summary>
    /// Update replication configuration EBS encryption key ARN request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ebsEncryptionKeyArn")]
    public string? EbsEncryptionKeyArn { get; init; }

    /// <summary>
    /// Update replication configuration bandwidth throttling request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bandwidthThrottling")]
    public int? BandwidthThrottling { get; init; }

    /// <summary>
    /// Update replication configuration data plane routing request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataPlaneRouting")]
    public string? DataPlaneRouting { get; init; }

    /// <summary>
    /// Update replication configuration create Public IP request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createPublicIP")]
    public bool? CreatePublicIp { get; init; }

    /// <summary>
    /// Update replication configuration Staging Area Tags request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stagingAreaTags")]
    public IReadOnlyDictionary<string, string>? StagingAreaTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Update replication configuration use Fips Endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useFipsEndpoint")]
    public bool? UseFipsEndpoint { get; init; }

    /// <summary>
    /// Update replication configuration Account ID request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountID")]
    public string? AccountId { get; init; }

    /// <summary>
    /// Update replication configuration internet protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("internetProtocol")]
    public string? InternetProtocol { get; init; }

    /// <summary>
    /// Update replication configuration store snapshot on local zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storeSnapshotOnLocalZone")]
    public bool? StoreSnapshotOnLocalZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfiguration")]
    public StorageConfiguration? StorageConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateReplicationConfigurationRequest? other)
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
            && AccountId.ValueEquals(other.AccountId)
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
        hash.AddValue(AccountId);
        hash.AddValue(InternetProtocol);
        hash.AddValue(StoreSnapshotOnLocalZone);
        hash.AddValue(StorageConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
