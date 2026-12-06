using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record LaunchConfigurationTemplate
{
    /// <summary>
    /// ID of the Launch Configuration Template.
    /// </summary>
    [JsonPropertyName("launchConfigurationTemplateID")]
    public required string LaunchConfigurationTemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of the Launch Configuration Template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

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
    /// Tags of the Launch Configuration Template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// EC2 launch template ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2LaunchTemplateID")]
    public string? Ec2LaunchTemplateId { get; init; }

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

    public virtual bool Equals(LaunchConfigurationTemplate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LaunchConfigurationTemplateId.ValueEquals(other.LaunchConfigurationTemplateId)
            && Arn.ValueEquals(other.Arn)
            && PostLaunchActions.ValueEquals(other.PostLaunchActions)
            && EnableMapAutoTagging.ValueEquals(other.EnableMapAutoTagging)
            && MapAutoTaggingMpeId.ValueEquals(other.MapAutoTaggingMpeId)
            && Tags.ValueEquals(other.Tags)
            && Ec2LaunchTemplateId.ValueEquals(other.Ec2LaunchTemplateId)
            && LaunchDisposition.ValueEquals(other.LaunchDisposition)
            && TargetInstanceTypeRightSizingMethod.ValueEquals(other.TargetInstanceTypeRightSizingMethod)
            && CopyPrivateIp.ValueEquals(other.CopyPrivateIp)
            && AssociatePublicIpAddress.ValueEquals(other.AssociatePublicIpAddress)
            && CopyTags.ValueEquals(other.CopyTags)
            && Licensing.ValueEquals(other.Licensing)
            && BootMode.ValueEquals(other.BootMode)
            && SmallVolumeMaxSize.ValueEquals(other.SmallVolumeMaxSize)
            && SmallVolumeConf.ValueEquals(other.SmallVolumeConf)
            && LargeVolumeConf.ValueEquals(other.LargeVolumeConf)
            && EnableParametersEncryption.ValueEquals(other.EnableParametersEncryption)
            && ParametersEncryptionKey.ValueEquals(other.ParametersEncryptionKey)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LaunchConfigurationTemplateId);
        hash.AddValue(Arn);
        hash.AddValue(PostLaunchActions);
        hash.AddValue(EnableMapAutoTagging);
        hash.AddValue(MapAutoTaggingMpeId);
        hash.AddValue(Tags);
        hash.AddValue(Ec2LaunchTemplateId);
        hash.AddValue(LaunchDisposition);
        hash.AddValue(TargetInstanceTypeRightSizingMethod);
        hash.AddValue(CopyPrivateIp);
        hash.AddValue(AssociatePublicIpAddress);
        hash.AddValue(CopyTags);
        hash.AddValue(Licensing);
        hash.AddValue(BootMode);
        hash.AddValue(SmallVolumeMaxSize);
        hash.AddValue(SmallVolumeConf);
        hash.AddValue(LargeVolumeConf);
        hash.AddValue(EnableParametersEncryption);
        hash.AddValue(ParametersEncryptionKey);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
