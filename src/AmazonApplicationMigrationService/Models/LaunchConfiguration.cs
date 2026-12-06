using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record LaunchConfiguration
{
    /// <summary>
    /// Launch configuration Source Server ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceServerID")]
    public string? SourceServerId { get; init; }

    /// <summary>
    /// Launch configuration name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Launch configuration EC2 Launch template ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2LaunchTemplateID")]
    public string? Ec2LaunchTemplateId { get; init; }

    /// <summary>
    /// Launch disposition for launch configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchDisposition")]
    public string? LaunchDisposition { get; init; }

    /// <summary>
    /// Launch configuration Target instance type right sizing method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetInstanceTypeRightSizingMethod")]
    public string? TargetInstanceTypeRightSizingMethod { get; init; }

    /// <summary>
    /// Copy Private IP during Launch Configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("copyPrivateIp")]
    public bool? CopyPrivateIp { get; init; }

    /// <summary>
    /// Copy Tags during Launch Configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("copyTags")]
    public bool? CopyTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licensing")]
    public Licensing? Licensing { get; init; }

    /// <summary>
    /// Launch configuration boot mode.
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
    /// Map auto tagging MPE ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mapAutoTaggingMpeID")]
    public string? MapAutoTaggingMpeId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
