using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationMapperSegment
{
    /// <summary>
    /// The unique identifier of the job that created this segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobID")]
    public string? JobId { get; init; }

    /// <summary>
    /// The unique identifier of the network migration execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkMigrationExecutionID")]
    public string? NetworkMigrationExecutionId { get; init; }

    /// <summary>
    /// The unique identifier of the network migration definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkMigrationDefinitionID")]
    public string? NetworkMigrationDefinitionId { get; init; }

    /// <summary>
    /// The unique identifier of the segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segmentID")]
    public string? SegmentId { get; init; }

    /// <summary>
    /// The category of the network migration segment. A segment groups the network constructs (such as VPCs, subnets, and security groups) that are migrated together. Valid values: WORKLOAD, APPLIANCE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segmentType")]
    public string? SegmentType { get; init; }

    /// <summary>
    /// The name of the segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description of the segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The logical identifier for the segment in the infrastructure code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logicalID")]
    public string? LogicalId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("checksum")]
    public Checksum? Checksum { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputS3Configuration")]
    public S3Configuration? OutputS3Configuration { get; init; }

    /// <summary>
    /// The timestamp when the segment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the segment was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// Scope tags for the segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeTags")]
    public IReadOnlyDictionary<string, string>? ScopeTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The target AWS account where this segment will be deployed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetAccount")]
    public string? TargetAccount { get; init; }

    /// <summary>
    /// A list of other segments that this segment depends on or references.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referencedSegments")]
    public IReadOnlyList<string>? ReferencedSegments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkMigrationMapperSegment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && NetworkMigrationExecutionId.ValueEquals(other.NetworkMigrationExecutionId)
            && NetworkMigrationDefinitionId.ValueEquals(other.NetworkMigrationDefinitionId)
            && SegmentId.ValueEquals(other.SegmentId)
            && SegmentType.ValueEquals(other.SegmentType)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && LogicalId.ValueEquals(other.LogicalId)
            && Checksum.ValueEquals(other.Checksum)
            && OutputS3Configuration.ValueEquals(other.OutputS3Configuration)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && ScopeTags.ValueEquals(other.ScopeTags)
            && TargetAccount.ValueEquals(other.TargetAccount)
            && ReferencedSegments.ValueEquals(other.ReferencedSegments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(NetworkMigrationExecutionId);
        hash.AddValue(NetworkMigrationDefinitionId);
        hash.AddValue(SegmentId);
        hash.AddValue(SegmentType);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(LogicalId);
        hash.AddValue(Checksum);
        hash.AddValue(OutputS3Configuration);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(ScopeTags);
        hash.AddValue(TargetAccount);
        hash.AddValue(ReferencedSegments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
