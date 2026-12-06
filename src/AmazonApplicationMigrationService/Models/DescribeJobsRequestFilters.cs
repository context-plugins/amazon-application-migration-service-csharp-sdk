using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record DescribeJobsRequestFilters
{
    /// <summary>
    /// Request to describe Job log filters by job ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobIDs")]
    public IReadOnlyList<string>? JobIDs { get; init; }

    /// <summary>
    /// Request to describe Job log filters by date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fromDate")]
    public string? FromDate { get; init; }

    /// <summary>
    /// Request to describe job log items by last date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toDate")]
    public string? ToDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeJobsRequestFilters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobIDs.ValueEquals(other.JobIDs)
            && FromDate.ValueEquals(other.FromDate)
            && ToDate.ValueEquals(other.ToDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobIDs);
        hash.AddValue(FromDate);
        hash.AddValue(ToDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
