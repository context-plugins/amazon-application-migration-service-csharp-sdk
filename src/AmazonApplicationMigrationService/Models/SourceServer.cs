using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record SourceServer
{
    /// <summary>
    /// Source server ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceServerID")]
    public string? SourceServerId { get; init; }

    /// <summary>
    /// Source server ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// Source server archived status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isArchived")]
    public bool? IsArchived { get; init; }

    /// <summary>
    /// Source server Tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchedInstance")]
    public LaunchedInstance? LaunchedInstance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataReplicationInfo")]
    public DataReplicationInfo? DataReplicationInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifeCycle")]
    public LifeCycle? LifeCycle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceProperties")]
    public SourceProperties? SourceProperties { get; init; }

    /// <summary>
    /// Source server replication type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicationType")]
    public string? ReplicationType { get; init; }

    /// <summary>
    /// Source server vCenter client id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vcenterClientID")]
    public string? VcenterClientId { get; init; }

    /// <summary>
    /// Source server application ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationID")]
    public string? ApplicationId { get; init; }

    /// <summary>
    /// Source server user provided ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userProvidedID")]
    public string? UserProvidedId { get; init; }

    /// <summary>
    /// Source server fqdn for action framework.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fqdnForActionFramework")]
    public string? FqdnForActionFramework { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorAction")]
    public SourceServerConnectorAction? ConnectorAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceServer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceServerId.ValueEquals(other.SourceServerId)
            && Arn.ValueEquals(other.Arn)
            && IsArchived.ValueEquals(other.IsArchived)
            && Tags.ValueEquals(other.Tags)
            && LaunchedInstance.ValueEquals(other.LaunchedInstance)
            && DataReplicationInfo.ValueEquals(other.DataReplicationInfo)
            && LifeCycle.ValueEquals(other.LifeCycle)
            && SourceProperties.ValueEquals(other.SourceProperties)
            && ReplicationType.ValueEquals(other.ReplicationType)
            && VcenterClientId.ValueEquals(other.VcenterClientId)
            && ApplicationId.ValueEquals(other.ApplicationId)
            && UserProvidedId.ValueEquals(other.UserProvidedId)
            && FqdnForActionFramework.ValueEquals(other.FqdnForActionFramework)
            && ConnectorAction.ValueEquals(other.ConnectorAction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceServerId);
        hash.AddValue(Arn);
        hash.AddValue(IsArchived);
        hash.AddValue(Tags);
        hash.AddValue(LaunchedInstance);
        hash.AddValue(DataReplicationInfo);
        hash.AddValue(LifeCycle);
        hash.AddValue(SourceProperties);
        hash.AddValue(ReplicationType);
        hash.AddValue(VcenterClientId);
        hash.AddValue(ApplicationId);
        hash.AddValue(UserProvidedId);
        hash.AddValue(FqdnForActionFramework);
        hash.AddValue(ConnectorAction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
