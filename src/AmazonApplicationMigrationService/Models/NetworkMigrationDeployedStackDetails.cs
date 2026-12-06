using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record NetworkMigrationDeployedStackDetails
{
    /// <summary>
    /// The current status of the deployed stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The physical ID of the CloudFormation stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stackPhysicalID")]
    public string? StackPhysicalId { get; init; }

    /// <summary>
    /// The logical ID of the stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stackLogicalID")]
    public string? StackLogicalId { get; init; }

    /// <summary>
    /// The ID of the segment that this stack was deployed for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segmentID")]
    public string? SegmentId { get; init; }

    /// <summary>
    /// The target AWS account where the stack was deployed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetAccount")]
    public string? TargetAccount { get; init; }

    /// <summary>
    /// A list of resources that failed to deploy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedResources")]
    public IReadOnlyList<NetworkMigrationFailedResourceDetails>? FailedResources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkMigrationDeployedStackDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && StackPhysicalId.ValueEquals(other.StackPhysicalId)
            && StackLogicalId.ValueEquals(other.StackLogicalId)
            && SegmentId.ValueEquals(other.SegmentId)
            && TargetAccount.ValueEquals(other.TargetAccount)
            && FailedResources.ValueEquals(other.FailedResources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(StackPhysicalId);
        hash.AddValue(StackLogicalId);
        hash.AddValue(SegmentId);
        hash.AddValue(TargetAccount);
        hash.AddValue(FailedResources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
