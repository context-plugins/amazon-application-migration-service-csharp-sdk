using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationStartNetworkMigrationCodeGenerationRequest
{
    /// <summary>
    /// The unique identifier of the network migration execution.
    /// </summary>
    [JsonPropertyName("networkMigrationExecutionID")]
    public required string NetworkMigrationExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the network migration definition.
    /// </summary>
    [JsonPropertyName("networkMigrationDefinitionID")]
    public required string NetworkMigrationDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The output format types for code generation, such as CloudFormation or Terraform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeGenerationOutputFormatTypes")]
    public IReadOnlyList<string>? CodeGenerationOutputFormatTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkMigrationStartNetworkMigrationCodeGenerationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkMigrationExecutionId.ValueEquals(other.NetworkMigrationExecutionId)
            && NetworkMigrationDefinitionId.ValueEquals(other.NetworkMigrationDefinitionId)
            && CodeGenerationOutputFormatTypes.ValueEquals(other.CodeGenerationOutputFormatTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkMigrationExecutionId);
        hash.AddValue(NetworkMigrationDefinitionId);
        hash.AddValue(CodeGenerationOutputFormatTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
