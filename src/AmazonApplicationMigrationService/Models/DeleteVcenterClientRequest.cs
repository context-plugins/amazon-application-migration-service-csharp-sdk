using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record DeleteVcenterClientRequest
{
    /// <summary>
    /// ID of resource to be deleted.
    /// </summary>
    [JsonPropertyName("vcenterClientID")]
    public required string VcenterClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
