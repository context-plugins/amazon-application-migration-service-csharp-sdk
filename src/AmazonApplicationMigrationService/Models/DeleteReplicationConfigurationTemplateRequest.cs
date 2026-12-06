using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record DeleteReplicationConfigurationTemplateRequest
{
    /// <summary>
    /// Request to delete Replication Configuration Template from service by Replication Configuration Template ID.
    /// </summary>
    [JsonPropertyName("replicationConfigurationTemplateID")]
    public required string ReplicationConfigurationTemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
