using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationMapperSegmentConstruct
{
    /// <summary>
    /// The unique identifier of the construct.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("constructID")]
    public string? ConstructId { get; init; }

    /// <summary>
    /// The type of the construct, such as VPC, subnet, security group, or route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("constructType")]
    public string? ConstructType { get; init; }

    /// <summary>
    /// The name of the construct.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description of the construct.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The logical identifier for the construct in the infrastructure code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logicalID")]
    public string? LogicalId { get; init; }

    /// <summary>
    /// Whether this construct is excluded from the migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excluded")]
    public bool? Excluded { get; init; }

    /// <summary>
    /// The timestamp when the construct was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the construct was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// The properties and configuration of the construct.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("properties")]
    public IReadOnlyDictionary<string, string>? Properties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkMigrationMapperSegmentConstruct? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConstructId.ValueEquals(other.ConstructId)
            && ConstructType.ValueEquals(other.ConstructType)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && LogicalId.ValueEquals(other.LogicalId)
            && Excluded.ValueEquals(other.Excluded)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Properties.ValueEquals(other.Properties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConstructId);
        hash.AddValue(ConstructType);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(LogicalId);
        hash.AddValue(Excluded);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Properties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
