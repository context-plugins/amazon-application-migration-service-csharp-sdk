using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record UpdateLaunchConfigurationTemplateRequest
{
    /// <summary>
    /// Launch Configuration Template ID.
    /// </summary>
    [JsonPropertyName("launchConfigurationTemplateID")]
    public required string LaunchConfigurationTemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// Launch configuration template map auto tagging MPE ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mapAutoTaggingMpeID")]
    public string? MapAutoTaggingMpeId { get; init; }

    /// <summary>
    /// Launch disposition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchDisposition")]
    public string? LaunchDisposition { get; init; }

    /// <summary>
    /// Target instance type right-sizing method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetInstanceTypeRightSizingMethod")]
    public string? TargetInstanceTypeRightSizingMethod { get; init; }

    /// <summary>
    /// Copy private Ip.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("copyPrivateIp")]
    public bool? CopyPrivateIp { get; init; }

    /// <summary>
    /// Associate public Ip address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("associatePublicIpAddress")]
    public bool? AssociatePublicIpAddress { get; init; }

    /// <summary>
    /// Copy tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("copyTags")]
    public bool? CopyTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licensing")]
    public Licensing? Licensing { get; init; }

    /// <summary>
    /// Launch configuration template boot mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bootMode")]
    public string? BootMode { get; init; }

    /// <summary>
    /// Small volume maximum size.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("smallVolumeMaxSize")]
    public int? SmallVolumeMaxSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("smallVolumeConf")]
    public LaunchTemplateDiskConf? SmallVolumeConf { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("largeVolumeConf")]
    public LaunchTemplateDiskConf? LargeVolumeConf { get; init; }

    /// <summary>
    /// Enable parameters encryption.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableParametersEncryption")]
    public bool? EnableParametersEncryption { get; init; }

    /// <summary>
    /// Parameters encryption key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parametersEncryptionKey")]
    public string? ParametersEncryptionKey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
