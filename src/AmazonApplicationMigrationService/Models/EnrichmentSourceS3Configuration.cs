using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record EnrichmentSourceS3Configuration
{
    /// <summary>
    /// The name of the S3 bucket containing the source import file.
    /// </summary>
    [JsonPropertyName("s3Bucket")]
    public required string S3Bucket
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The AWS account ID of the S3 bucket owner.
    /// </summary>
    [JsonPropertyName("s3BucketOwner")]
    public required string S3BucketOwner
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The S3 key (path) for the source import file.
    /// </summary>
    [JsonPropertyName("s3Key")]
    public required string S3Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
