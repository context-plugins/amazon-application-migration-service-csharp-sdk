using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ExportTask
{
    /// <summary>
    /// Export task id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exportID")]
    public string? ExportId { get; init; }

    /// <summary>
    /// ExportTask arn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// Export task s3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Bucket")]
    public string? S3Bucket { get; init; }

    /// <summary>
    /// Export task s3 key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Key")]
    public string? S3Key { get; init; }

    /// <summary>
    /// Export task s3 bucket owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3BucketOwner")]
    public string? S3BucketOwner { get; init; }

    /// <summary>
    /// Export task creation datetime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public string? CreationDateTime { get; init; }

    /// <summary>
    /// Export task end datetime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endDateTime")]
    public string? EndDateTime { get; init; }

    /// <summary>
    /// Export task status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Export task progress percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressPercentage")]
    public double? ProgressPercentage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public ExportTaskSummary? Summary { get; init; }

    /// <summary>
    /// Export task tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportTask? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExportId.ValueEquals(other.ExportId)
            && Arn.ValueEquals(other.Arn)
            && S3Bucket.ValueEquals(other.S3Bucket)
            && S3Key.ValueEquals(other.S3Key)
            && S3BucketOwner.ValueEquals(other.S3BucketOwner)
            && CreationDateTime.ValueEquals(other.CreationDateTime)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && Status.ValueEquals(other.Status)
            && ProgressPercentage.ValueEquals(other.ProgressPercentage)
            && Summary.ValueEquals(other.Summary)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExportId);
        hash.AddValue(Arn);
        hash.AddValue(S3Bucket);
        hash.AddValue(S3Key);
        hash.AddValue(S3BucketOwner);
        hash.AddValue(CreationDateTime);
        hash.AddValue(EndDateTime);
        hash.AddValue(Status);
        hash.AddValue(ProgressPercentage);
        hash.AddValue(Summary);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
