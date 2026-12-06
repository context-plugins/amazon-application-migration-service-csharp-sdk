using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationUpdateNetworkMigrationDefinitionRequest
{
    /// <summary>
    /// The unique identifier of the network migration definition to update.
    /// </summary>
    [JsonPropertyName("networkMigrationDefinitionID")]
    public required string NetworkMigrationDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated name of the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The updated description of the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The updated list of source configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceConfigurations")]
    public IReadOnlyList<SourceConfiguration>? SourceConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetS3Configuration")]
    public TargetS3ConfigurationUpdate? TargetS3Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetNetwork")]
    public TargetNetworkUpdate? TargetNetwork { get; init; }

    /// <summary>
    /// The updated target deployment configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetDeployment")]
    public string? TargetDeployment { get; init; }

    /// <summary>
    /// Updates whether the migration creates new target VPCs or uses existing ones. Set to USE_EXISTING to migrate into existing VPCs in the target account, or to CREATE_NEW to provision new target VPCs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcProvisioningStrategy")]
    public string? VpcProvisioningStrategy { get; init; }

    /// <summary>
    /// The updated list of CIDR mappings that map original source CIDR ranges to updated target CIDR ranges. CIDR mappings can be provided only when vpcProvisioningStrategy is set to USE_EXISTING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cidrMappings")]
    public IReadOnlyList<CidrMapping>? CidrMappings { get; init; }

    /// <summary>
    /// The updated scope tags for the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeTags")]
    public IReadOnlyDictionary<string, string>? ScopeTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkMigrationUpdateNetworkMigrationDefinitionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkMigrationDefinitionId.ValueEquals(other.NetworkMigrationDefinitionId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SourceConfigurations.ValueEquals(other.SourceConfigurations)
            && TargetS3Configuration.ValueEquals(other.TargetS3Configuration)
            && TargetNetwork.ValueEquals(other.TargetNetwork)
            && TargetDeployment.ValueEquals(other.TargetDeployment)
            && VpcProvisioningStrategy.ValueEquals(other.VpcProvisioningStrategy)
            && CidrMappings.ValueEquals(other.CidrMappings)
            && ScopeTags.ValueEquals(other.ScopeTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkMigrationDefinitionId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(SourceConfigurations);
        hash.AddValue(TargetS3Configuration);
        hash.AddValue(TargetNetwork);
        hash.AddValue(TargetDeployment);
        hash.AddValue(VpcProvisioningStrategy);
        hash.AddValue(CidrMappings);
        hash.AddValue(ScopeTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
