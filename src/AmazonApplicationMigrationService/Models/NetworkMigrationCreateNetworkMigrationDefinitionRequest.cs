using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationCreateNetworkMigrationDefinitionRequest
{
    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The name of the network migration definition.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of source configurations for the network migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceConfigurations")]
    public IReadOnlyList<SourceConfiguration>? SourceConfigurations { get; init; }

    [JsonPropertyName("targetS3Configuration")]
    public required TargetS3Configuration TargetS3Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("targetNetwork")]
    public required TargetNetwork TargetNetwork
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The target deployment configuration for the migrated network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetDeployment")]
    public string? TargetDeployment { get; init; }

    /// <summary>
    /// Specifies whether to create new target VPCs or use existing ones. Set to CREATE_NEW to provision new target VPCs as part of the migration, or USE_EXISTING to migrate into existing VPCs in the target account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcProvisioningStrategy")]
    public string? VpcProvisioningStrategy { get; init; }

    /// <summary>
    /// A list of CIDR mappings that map original source CIDR ranges to updated target CIDR ranges. CIDR mappings can be provided only when vpcProvisioningStrategy is set to USE_EXISTING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cidrMappings")]
    public IReadOnlyList<CidrMapping>? CidrMappings { get; init; }

    /// <summary>
    /// Tags to assign to the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Scope tags for the network migration definition to control access and organization.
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

    public virtual bool Equals(NetworkMigrationCreateNetworkMigrationDefinitionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SourceConfigurations.ValueEquals(other.SourceConfigurations)
            && TargetS3Configuration.ValueEquals(other.TargetS3Configuration)
            && TargetNetwork.ValueEquals(other.TargetNetwork)
            && TargetDeployment.ValueEquals(other.TargetDeployment)
            && VpcProvisioningStrategy.ValueEquals(other.VpcProvisioningStrategy)
            && CidrMappings.ValueEquals(other.CidrMappings)
            && Tags.ValueEquals(other.Tags)
            && ScopeTags.ValueEquals(other.ScopeTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(SourceConfigurations);
        hash.AddValue(TargetS3Configuration);
        hash.AddValue(TargetNetwork);
        hash.AddValue(TargetDeployment);
        hash.AddValue(VpcProvisioningStrategy);
        hash.AddValue(CidrMappings);
        hash.AddValue(Tags);
        hash.AddValue(ScopeTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
