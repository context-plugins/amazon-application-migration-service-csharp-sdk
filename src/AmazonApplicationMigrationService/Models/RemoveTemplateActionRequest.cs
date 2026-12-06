using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record RemoveTemplateActionRequest
{
    /// <summary>
    /// Launch configuration template ID of the post migration custom action to remove.
    /// </summary>
    [JsonPropertyName("launchConfigurationTemplateID")]
    public required string LaunchConfigurationTemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Template post migration custom action ID to remove.
    /// </summary>
    [JsonPropertyName("actionID")]
    public required string ActionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
