using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record UpdateReplicationConfigurationTemplateRequest
{
    /// <summary>
    /// Update replication configuration template template ID request.
    /// </summary>
    [JsonPropertyName("replicationConfigurationTemplateID")]
    public required string ReplicationConfigurationTemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Update replication configuration template ARN request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// Update replication configuration template Staging Area subnet ID request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stagingAreaSubnetId")]
    public string? StagingAreaSubnetId { get; init; }

    /// <summary>
    /// Update replication configuration template associate default Application Migration Service Security group request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("associateDefaultSecurityGroup")]
    public bool? AssociateDefaultSecurityGroup { get; init; }

    /// <summary>
    /// Update replication configuration template Replication Server Security groups IDs request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationServersSecurityGroupsIDs")]
    public IReadOnlyList<string>? ReplicationServersSecurityGroupsIDs { get; init; }

    /// <summary>
    /// Update replication configuration template Replication Server instance type request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationServerInstanceType")]
    public string? ReplicationServerInstanceType { get; init; }

    /// <summary>
    /// Update replication configuration template use dedicated Replication Server request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useDedicatedReplicationServer")]
    public bool? UseDedicatedReplicationServer { get; init; }

    /// <summary>
    /// Update replication configuration template use default large Staging Disk type request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultLargeStagingDiskType")]
    public string? DefaultLargeStagingDiskType { get; init; }

    /// <summary>
    /// Update replication configuration template EBS encryption request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ebsEncryption")]
    public string? EbsEncryption { get; init; }

    /// <summary>
    /// Update replication configuration template EBS encryption key ARN request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ebsEncryptionKeyArn")]
    public string? EbsEncryptionKeyArn { get; init; }

    /// <summary>
    /// Update replication configuration template bandwidth throttling request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bandwidthThrottling")]
    public int? BandwidthThrottling { get; init; }

    /// <summary>
    /// Update replication configuration template data plane routing request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataPlaneRouting")]
    public string? DataPlaneRouting { get; init; }

    /// <summary>
    /// Update replication configuration template create Public IP request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createPublicIP")]
    public bool? CreatePublicIp { get; init; }

    /// <summary>
    /// Update replication configuration template Staging Area Tags request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stagingAreaTags")]
    public IReadOnlyDictionary<string, string>? StagingAreaTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Update replication configuration template use Fips Endpoint request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("useFipsEndpoint")]
    public bool? UseFipsEndpoint { get; init; }

    /// <summary>
    /// Update replication configuration template internet protocol request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("internetProtocol")]
    public string? InternetProtocol { get; init; }

    /// <summary>
    /// Update replication configuration template store snapshot on local zone request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storeSnapshotOnLocalZone")]
    public bool? StoreSnapshotOnLocalZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfiguration")]
    public StorageConfiguration? StorageConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateReplicationConfigurationTemplateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationConfigurationTemplateId.ValueEquals(other.ReplicationConfigurationTemplateId)
            && Arn.ValueEquals(other.Arn)
            && StagingAreaSubnetId.ValueEquals(other.StagingAreaSubnetId)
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
            && InternetProtocol.ValueEquals(other.InternetProtocol)
            && StoreSnapshotOnLocalZone.ValueEquals(other.StoreSnapshotOnLocalZone)
            && StorageConfiguration.ValueEquals(other.StorageConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationConfigurationTemplateId);
        hash.AddValue(Arn);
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
        hash.AddValue(InternetProtocol);
        hash.AddValue(StoreSnapshotOnLocalZone);
        hash.AddValue(StorageConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
