using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record DeleteLaunchConfigurationTemplateRequest
{
    /// <summary>
    /// ID of resource to be deleted.
    /// </summary>
    [JsonPropertyName("launchConfigurationTemplateID")]
    public required string LaunchConfigurationTemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
