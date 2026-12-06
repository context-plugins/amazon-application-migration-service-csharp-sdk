using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationDefinition
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The unique identifier of the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkMigrationDefinitionID")]
    public string? NetworkMigrationDefinitionId { get; init; }

    /// <summary>
    /// The name of the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetS3Configuration")]
    public TargetS3Configuration? TargetS3Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetNetwork")]
    public TargetNetwork? TargetNetwork { get; init; }

    /// <summary>
    /// The target deployment configuration for the migrated network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetDeployment")]
    public string? TargetDeployment { get; init; }

    /// <summary>
    /// Indicates whether the migration creates new target VPCs or uses existing ones. CREATE_NEW provisions new target VPCs; USE_EXISTING migrates into existing VPCs in the target account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcProvisioningStrategy")]
    public string? VpcProvisioningStrategy { get; init; }

    /// <summary>
    /// A list of CIDR mappings that map original source CIDR ranges to updated target CIDR ranges. CIDR mappings apply only when vpcProvisioningStrategy is set to USE_EXISTING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cidrMappings")]
    public IReadOnlyList<CidrMapping>? CidrMappings { get; init; }

    /// <summary>
    /// The timestamp when the network migration definition was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the network migration definition was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// Tags assigned to the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Scope tags for the network migration definition.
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

    public virtual bool Equals(NetworkMigrationDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && NetworkMigrationDefinitionId.ValueEquals(other.NetworkMigrationDefinitionId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SourceConfigurations.ValueEquals(other.SourceConfigurations)
            && TargetS3Configuration.ValueEquals(other.TargetS3Configuration)
            && TargetNetwork.ValueEquals(other.TargetNetwork)
            && TargetDeployment.ValueEquals(other.TargetDeployment)
            && VpcProvisioningStrategy.ValueEquals(other.VpcProvisioningStrategy)
            && CidrMappings.ValueEquals(other.CidrMappings)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Tags.ValueEquals(other.Tags)
            && ScopeTags.ValueEquals(other.ScopeTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(NetworkMigrationDefinitionId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(SourceConfigurations);
        hash.AddValue(TargetS3Configuration);
        hash.AddValue(TargetNetwork);
        hash.AddValue(TargetDeployment);
        hash.AddValue(VpcProvisioningStrategy);
        hash.AddValue(CidrMappings);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Tags);
        hash.AddValue(ScopeTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
