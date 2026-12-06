using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationCodeGenerationSegment
{
    /// <summary>
    /// The unique identifier of the code generation job.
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
    /// The type of the segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segmentType")]
    public string? SegmentType { get; init; }

    /// <summary>
    /// The logical identifier for the segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logicalID")]
    public string? LogicalId { get; init; }

    /// <summary>
    /// The ID of the mapper segment that this code generation segment was created from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mapperSegmentID")]
    public string? MapperSegmentId { get; init; }

    /// <summary>
    /// A list of artifacts generated for this segment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("artifacts")]
    public IReadOnlyList<NetworkMigrationCodeGenerationArtifact>? Artifacts { get; init; }

    /// <summary>
    /// A list of other segments that this segment depends on or references.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referencedSegments")]
    public IReadOnlyList<string>? ReferencedSegments { get; init; }

    /// <summary>
    /// The timestamp when the segment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkMigrationCodeGenerationSegment? other)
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
            && LogicalId.ValueEquals(other.LogicalId)
            && MapperSegmentId.ValueEquals(other.MapperSegmentId)
            && Artifacts.ValueEquals(other.Artifacts)
            && ReferencedSegments.ValueEquals(other.ReferencedSegments)
            && CreatedAt.ValueEquals(other.CreatedAt)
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
        hash.AddValue(LogicalId);
        hash.AddValue(MapperSegmentId);
        hash.AddValue(Artifacts);
        hash.AddValue(ReferencedSegments);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
