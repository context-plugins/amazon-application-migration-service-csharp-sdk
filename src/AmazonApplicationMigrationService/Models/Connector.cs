using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record Connector
{
    /// <summary>
    /// Connector ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorID")]
    public string? ConnectorId { get; init; }

    /// <summary>
    /// Connector name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Connector SSM instance ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssmInstanceID")]
    public string? SsmInstanceId { get; init; }

    /// <summary>
    /// Connector arn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// Connector tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssmCommandConfig")]
    public ConnectorSsmCommandConfig? SsmCommandConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Connector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectorId.ValueEquals(other.ConnectorId)
            && Name.ValueEquals(other.Name)
            && SsmInstanceId.ValueEquals(other.SsmInstanceId)
            && Arn.ValueEquals(other.Arn)
            && Tags.ValueEquals(other.Tags)
            && SsmCommandConfig.ValueEquals(other.SsmCommandConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectorId);
        hash.AddValue(Name);
        hash.AddValue(SsmInstanceId);
        hash.AddValue(Arn);
        hash.AddValue(Tags);
        hash.AddValue(SsmCommandConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
