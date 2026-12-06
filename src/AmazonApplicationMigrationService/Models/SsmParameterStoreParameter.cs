using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record SsmParameterStoreParameter
{
    /// <summary>
    /// AWS Systems Manager Parameter Store parameter type.
    /// </summary>
    [JsonPropertyName("parameterType")]
    public required string ParameterType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// AWS Systems Manager Parameter Store parameter name.
    /// </summary>
    [JsonPropertyName("parameterName")]
    public required string ParameterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
