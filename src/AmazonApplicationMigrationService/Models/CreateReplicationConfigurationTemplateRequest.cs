using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record CreateReplicationConfigurationTemplateRequest
{
    /// <summary>
    /// Request to configure the Staging Area subnet ID during Replication Settings template creation.
    /// </summary>
    [JsonPropertyName("stagingAreaSubnetId")]
    public required string StagingAreaSubnetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Request to associate the default Application Migration Service Security group with the Replication Settings template.
    /// </summary>
    [JsonPropertyName("associateDefaultSecurityGroup")]
    public required bool AssociateDefaultSecurityGroup { get; init; }

    /// <summary>
    /// Request to configure the Replication Server Security group ID during Replication Settings template creation.
    /// </summary>
    [JsonPropertyName("replicationServersSecurityGroupsIDs")]
    public required IReadOnlyList<string> ReplicationServersSecurityGroupsIDs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Request to configure the Replication Server instance type during Replication Settings template creation.
    /// </summary>
    [JsonPropertyName("replicationServerInstanceType")]
    public required string ReplicationServerInstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Request to use Dedicated Replication Servers during Replication Settings template creation.
    /// </summary>
    [JsonPropertyName("useDedicatedReplicationServer")]
    public required bool UseDedicatedReplicationServer { get; init; }

    /// <summary>
    /// Request to configure the default large staging disk EBS volume type during Replication Settings template creation.
    /// </summary>
    [JsonPropertyName("defaultLargeStagingDiskType")]
    public required string DefaultLargeStagingDiskType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Request to configure EBS encryption during Replication Settings template creation.
    /// </summary>
    [JsonPropertyName("ebsEncryption")]
    public required string EbsEncryption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Request to configure an EBS encryption key during Replication Settings template creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ebsEncryptionKeyArn")]
    public string? EbsEncryptionKeyArn { get; init; }

    /// <summary>
    /// Request to configure bandwidth throttling during Replication Settings template creation.
    /// </summary>
    [JsonPropertyName("bandwidthThrottling")]
    public required int BandwidthThrottling { get; init; }

    /// <summary>
    /// Request to configure data plane routing during Replication Settings template creation.
    /// </summary>
    [JsonPropertyName("dataPlaneRouting")]
    public required string DataPlaneRouting
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Request to create Public IP during Replication Settings template creation.
    /// </summary>
    [JsonPropertyName("createPublicIP")]
    public required bool CreatePublicIp { get; init; }

    /// <summary>
    /// Request to configure Staging Area tags during Replication Settings template creation.
    /// </summary>
    [JsonPropertyName("stagingAreaTags")]
    public required IReadOnlyDictionary<string, string> StagingAreaTags
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Request to use Fips Endpoint during Replication Settings template creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useFipsEndpoint")]
    public bool? UseFipsEndpoint { get; init; }

    /// <summary>
    /// Request to configure tags during Replication Settings template creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Request to configure the internet protocol to IPv4 or IPv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("internetProtocol")]
    public string? InternetProtocol { get; init; }

    /// <summary>
    /// Request to store snapshot on local zone during Replication Settings template creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storeSnapshotOnLocalZone")]
    public bool? StoreSnapshotOnLocalZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfiguration")]
    public StorageConfiguration? StorageConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateReplicationConfigurationTemplateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StagingAreaSubnetId.ValueEquals(other.StagingAreaSubnetId)
            && AssociateDefaultSecurityGroup.ValueEquals(other.AssociateDefaultSecurityGroup)
            && ReplicationServersSecurityGroupsIDs.ValueEquals(other.ReplicationServersSecurityGroupsIDs)
            && ReplicationServerInstanceType.ValueEquals(other.ReplicationServerInstanceType)
            && UseDedicatedReplicationServer.ValueEquals(other.UseDedicatedReplicationServer)
            && DefaultLargeStagingDiskType.ValueEquals(other.DefaultLargeStagingDiskType)
            && EbsEncryption.ValueEquals(other.EbsEncryption)
            && EbsEncryptionKeyArn.ValueEquals(other.EbsEncryptionKeyArn)
            && BandwidthThrottling.ValueEquals(other.BandwidthThrottling)
            && DataPlaneRouting.ValueEquals(other.DataPlaneRouting)
            && CreatePublicIp.ValueEquals(other.CreatePublicIp)
            && StagingAreaTags.ValueEquals(other.StagingAreaTags)
            && UseFipsEndpoint.ValueEquals(other.UseFipsEndpoint)
            && Tags.ValueEquals(other.Tags)
            && InternetProtocol.ValueEquals(other.InternetProtocol)
            && StoreSnapshotOnLocalZone.ValueEquals(other.StoreSnapshotOnLocalZone)
            && StorageConfiguration.ValueEquals(other.StorageConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StagingAreaSubnetId);
        hash.AddValue(AssociateDefaultSecurityGroup);
        hash.AddValue(ReplicationServersSecurityGroupsIDs);
        hash.AddValue(ReplicationServerInstanceType);
        hash.AddValue(UseDedicatedReplicationServer);
        hash.AddValue(DefaultLargeStagingDiskType);
        hash.AddValue(EbsEncryption);
        hash.AddValue(EbsEncryptionKeyArn);
        hash.AddValue(BandwidthThrottling);
        hash.AddValue(DataPlaneRouting);
        hash.AddValue(CreatePublicIp);
        hash.AddValue(StagingAreaTags);
        hash.AddValue(UseFipsEndpoint);
        hash.AddValue(Tags);
        hash.AddValue(InternetProtocol);
        hash.AddValue(StoreSnapshotOnLocalZone);
        hash.AddValue(StorageConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
