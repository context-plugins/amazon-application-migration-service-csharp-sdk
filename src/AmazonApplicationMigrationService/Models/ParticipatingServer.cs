using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ParticipatingServer
{
    /// <summary>
    /// Participating server Source Server ID.
    /// </summary>
    [JsonPropertyName("sourceServerID")]
    public required string SourceServerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Participating server launch status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchStatus")]
    public string? LaunchStatus { get; init; }

    /// <summary>
    /// Participating server's launched ec2 instance ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchedEc2InstanceID")]
    public string? LaunchedEc2InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postLaunchActionsStatus")]
    public PostLaunchActionsStatus? PostLaunchActionsStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
