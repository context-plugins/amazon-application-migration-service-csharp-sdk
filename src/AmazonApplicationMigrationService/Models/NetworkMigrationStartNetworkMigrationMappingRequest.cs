using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationStartNetworkMigrationMappingRequest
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
    /// The security group mapping strategy to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroupMappingStrategy")]
    public string? SecurityGroupMappingStrategy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
