using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record PostLaunchActionsStatus
{
    /// <summary>
    /// Time where the AWS Systems Manager was detected as running on the Test or Cutover instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ssmAgentDiscoveryDatetime")]
    public string? SsmAgentDiscoveryDatetime { get; init; }

    /// <summary>
    /// List of Post Launch Action status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postLaunchActionsLaunchStatusList")]
    public IReadOnlyList<JobPostLaunchActionsLaunchStatus>? PostLaunchActionsLaunchStatusList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PostLaunchActionsStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SsmAgentDiscoveryDatetime.ValueEquals(other.SsmAgentDiscoveryDatetime)
            && PostLaunchActionsLaunchStatusList.ValueEquals(other.PostLaunchActionsLaunchStatusList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SsmAgentDiscoveryDatetime);
        hash.AddValue(PostLaunchActionsLaunchStatusList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
