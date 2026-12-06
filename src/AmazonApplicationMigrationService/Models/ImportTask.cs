using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ImportTask
{
    /// <summary>
    /// Import task id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importID")]
    public string? ImportId { get; init; }

    /// <summary>
    /// ImportTask arn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3BucketSource")]
    public S3BucketSource? S3BucketSource { get; init; }

    /// <summary>
    /// Import task creation datetime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDateTime")]
    public string? CreationDateTime { get; init; }

    /// <summary>
    /// Import task end datetime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endDateTime")]
    public string? EndDateTime { get; init; }

    /// <summary>
    /// Import task status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Import task progress percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressPercentage")]
    public double? ProgressPercentage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public ImportTaskSummary? Summary { get; init; }

    /// <summary>
    /// Import task tags.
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

    public virtual bool Equals(ImportTask? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImportId.ValueEquals(other.ImportId)
            && Arn.ValueEquals(other.Arn)
            && S3BucketSource.ValueEquals(other.S3BucketSource)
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
        hash.AddValue(ImportId);
        hash.AddValue(Arn);
        hash.AddValue(S3BucketSource);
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
