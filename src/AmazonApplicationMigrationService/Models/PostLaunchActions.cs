using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record PostLaunchActions
{
    /// <summary>
    /// Deployment type in which AWS Systems Manager Documents will be executed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deployment")]
    public string? Deployment { get; init; }

    /// <summary>
    /// AWS Systems Manager Command's logs S3 log bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3LogBucket")]
    public string? S3LogBucket { get; init; }

    /// <summary>
    /// AWS Systems Manager Command's logs S3 output key prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3OutputKeyPrefix")]
    public string? S3OutputKeyPrefix { get; init; }

    /// <summary>
    /// AWS Systems Manager Command's CloudWatch log group name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudWatchLogGroupName")]
    public string? CloudWatchLogGroupName { get; init; }

    /// <summary>
    /// AWS Systems Manager Documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssmDocuments")]
    public IReadOnlyList<SsmDocument>? SsmDocuments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PostLaunchActions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Deployment.ValueEquals(other.Deployment)
            && S3LogBucket.ValueEquals(other.S3LogBucket)
            && S3OutputKeyPrefix.ValueEquals(other.S3OutputKeyPrefix)
            && CloudWatchLogGroupName.ValueEquals(other.CloudWatchLogGroupName)
            && SsmDocuments.ValueEquals(other.SsmDocuments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Deployment);
        hash.AddValue(S3LogBucket);
        hash.AddValue(S3OutputKeyPrefix);
        hash.AddValue(CloudWatchLogGroupName);
        hash.AddValue(SsmDocuments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
