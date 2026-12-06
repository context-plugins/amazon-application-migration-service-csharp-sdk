using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record UpdateLaunchConfigurationRequest
{
    /// <summary>
    /// Update Launch configuration by Source Server ID request.
    /// </summary>
    [JsonPropertyName("sourceServerID")]
    public required string SourceServerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Update Launch configuration name request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Update Launch configuration launch disposition request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchDisposition")]
    public string? LaunchDisposition { get; init; }

    /// <summary>
    /// Update Launch configuration Target instance right sizing request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetInstanceTypeRightSizingMethod")]
    public string? TargetInstanceTypeRightSizingMethod { get; init; }

    /// <summary>
    /// Update Launch configuration copy Private IP request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("copyPrivateIp")]
    public bool? CopyPrivateIp { get; init; }

    /// <summary>
    /// Update Launch configuration copy Tags request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("copyTags")]
    public bool? CopyTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licensing")]
    public Licensing? Licensing { get; init; }

    /// <summary>
    /// Update Launch configuration boot mode request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bootMode")]
    public string? BootMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postLaunchActions")]
    public PostLaunchActions? PostLaunchActions { get; init; }

    /// <summary>
    /// Enable map auto tagging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableMapAutoTagging")]
    public bool? EnableMapAutoTagging { get; init; }

    /// <summary>
    /// Launch configuration map auto tagging MPE ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mapAutoTaggingMpeID")]
    public string? MapAutoTaggingMpeId { get; init; }

    /// <summary>
    /// Update Launch configuration Account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountID")]
    public string? AccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
