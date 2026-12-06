using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ConnectorSsmCommandConfig
{
    /// <summary>
    /// Connector SSM command config S3 output enabled.
    /// </summary>
    [JsonPropertyName("s3OutputEnabled")]
    public required bool S3OutputEnabled { get; init; }

    /// <summary>
    /// Connector SSM command config output S3 bucket name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputS3BucketName")]
    public string? OutputS3BucketName { get; init; }

    /// <summary>
    /// Connector SSM command config CloudWatch output enabled.
    /// </summary>
    [JsonPropertyName("cloudWatchOutputEnabled")]
    public required bool CloudWatchOutputEnabled { get; init; }

    /// <summary>
    /// Connector SSM command config CloudWatch log group name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudWatchLogGroupName")]
    public string? CloudWatchLogGroupName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
