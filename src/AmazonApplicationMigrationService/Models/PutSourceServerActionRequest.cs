using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record PutSourceServerActionRequest
{
    /// <summary>
    /// Source server ID.
    /// </summary>
    [JsonPropertyName("sourceServerID")]
    public required string SourceServerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Source server post migration custom action name.
    /// </summary>
    [JsonPropertyName("actionName")]
    public required string ActionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Source server post migration custom action document identifier.
    /// </summary>
    [JsonPropertyName("documentIdentifier")]
    public required string DocumentIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Source server post migration custom action order.
    /// </summary>
    [JsonPropertyName("order")]
    public required int Order { get; init; }

    /// <summary>
    /// Source server post migration custom action ID.
    /// </summary>
    [JsonPropertyName("actionID")]
    public required string ActionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Source server post migration custom action document version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentVersion")]
    public string? DocumentVersion { get; init; }

    /// <summary>
    /// Source server post migration custom action active status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("active")]
    public bool? Active { get; init; }

    /// <summary>
    /// Source server post migration custom action timeout in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }

    /// <summary>
    /// Source server post migration custom action must succeed for cutover.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mustSucceedForCutover")]
    public bool? MustSucceedForCutover { get; init; }

    /// <summary>
    /// Source server post migration custom action parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JsonElement>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Source server post migration custom action external parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalParameters")]
    public IReadOnlyDictionary<string, SsmExternalParameter>? ExternalParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Source server post migration custom action description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Source server post migration custom action category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    /// <summary>
    /// Source server post migration custom account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountID")]
    public string? AccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutSourceServerActionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceServerId.ValueEquals(other.SourceServerId)
            && ActionName.ValueEquals(other.ActionName)
            && DocumentIdentifier.ValueEquals(other.DocumentIdentifier)
            && Order.ValueEquals(other.Order)
            && ActionId.ValueEquals(other.ActionId)
            && DocumentVersion.ValueEquals(other.DocumentVersion)
            && Active.ValueEquals(other.Active)
            && TimeoutSeconds.ValueEquals(other.TimeoutSeconds)
            && MustSucceedForCutover.ValueEquals(other.MustSucceedForCutover)
            && Parameters.ValueEquals(other.Parameters)
            && ExternalParameters.ValueEquals(other.ExternalParameters)
            && Description.ValueEquals(other.Description)
            && Category.ValueEquals(other.Category)
            && AccountId.ValueEquals(other.AccountId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceServerId);
        hash.AddValue(ActionName);
        hash.AddValue(DocumentIdentifier);
        hash.AddValue(Order);
        hash.AddValue(ActionId);
        hash.AddValue(DocumentVersion);
        hash.AddValue(Active);
        hash.AddValue(TimeoutSeconds);
        hash.AddValue(MustSucceedForCutover);
        hash.AddValue(Parameters);
        hash.AddValue(ExternalParameters);
        hash.AddValue(Description);
        hash.AddValue(Category);
        hash.AddValue(AccountId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
