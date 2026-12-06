using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record TemplateActionDocument
{
    /// <summary>
    /// Template post migration custom action ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionID")]
    public string? ActionId { get; init; }

    /// <summary>
    /// Template post migration custom action name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionName")]
    public string? ActionName { get; init; }

    /// <summary>
    /// Template post migration custom action document identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentIdentifier")]
    public string? DocumentIdentifier { get; init; }

    /// <summary>
    /// Template post migration custom action order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("order")]
    public int? Order { get; init; }

    /// <summary>
    /// Template post migration custom action document version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentVersion")]
    public string? DocumentVersion { get; init; }

    /// <summary>
    /// Template post migration custom action active status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("active")]
    public bool? Active { get; init; }

    /// <summary>
    /// Template post migration custom action timeout in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }

    /// <summary>
    /// Template post migration custom action must succeed for cutover.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mustSucceedForCutover")]
    public bool? MustSucceedForCutover { get; init; }

    /// <summary>
    /// Template post migration custom action parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JsonElement>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Operating system eligible for this template post migration custom action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operatingSystem")]
    public string? OperatingSystem { get; init; }

    /// <summary>
    /// Template post migration custom action external parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalParameters")]
    public IReadOnlyDictionary<string, SsmExternalParameter>? ExternalParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Template post migration custom action description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Template post migration custom action category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public string? Category { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TemplateActionDocument? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionId.ValueEquals(other.ActionId)
            && ActionName.ValueEquals(other.ActionName)
            && DocumentIdentifier.ValueEquals(other.DocumentIdentifier)
            && Order.ValueEquals(other.Order)
            && DocumentVersion.ValueEquals(other.DocumentVersion)
            && Active.ValueEquals(other.Active)
            && TimeoutSeconds.ValueEquals(other.TimeoutSeconds)
            && MustSucceedForCutover.ValueEquals(other.MustSucceedForCutover)
            && Parameters.ValueEquals(other.Parameters)
            && OperatingSystem.ValueEquals(other.OperatingSystem)
            && ExternalParameters.ValueEquals(other.ExternalParameters)
            && Description.ValueEquals(other.Description)
            && Category.ValueEquals(other.Category)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionId);
        hash.AddValue(ActionName);
        hash.AddValue(DocumentIdentifier);
        hash.AddValue(Order);
        hash.AddValue(DocumentVersion);
        hash.AddValue(Active);
        hash.AddValue(TimeoutSeconds);
        hash.AddValue(MustSucceedForCutover);
        hash.AddValue(Parameters);
        hash.AddValue(OperatingSystem);
        hash.AddValue(ExternalParameters);
        hash.AddValue(Description);
        hash.AddValue(Category);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
