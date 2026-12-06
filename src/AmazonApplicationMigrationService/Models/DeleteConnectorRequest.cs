using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record DeleteConnectorRequest
{
    /// <summary>
    /// Delete Connector request connector ID.
    /// </summary>
    [JsonPropertyName("connectorID")]
    public required string ConnectorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
