using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record SsmDocument
{
    /// <summary>
    /// User-friendly name for the AWS Systems Manager Document.
    /// </summary>
    [JsonPropertyName("actionName")]
    public required string ActionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// AWS Systems Manager Document name or full ARN.
    /// </summary>
    [JsonPropertyName("ssmDocumentName")]
    public required string SsmDocumentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// AWS Systems Manager Document timeout seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }

    /// <summary>
    /// If true, Cutover will not be enabled if the document has failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mustSucceedForCutover")]
    public bool? MustSucceedForCutover { get; init; }

    /// <summary>
    /// AWS Systems Manager Document parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JsonElement>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// AWS Systems Manager Document external parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalParameters")]
    public IReadOnlyDictionary<string, SsmExternalParameter>? ExternalParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SsmDocument? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionName.ValueEquals(other.ActionName)
            && SsmDocumentName.ValueEquals(other.SsmDocumentName)
            && TimeoutSeconds.ValueEquals(other.TimeoutSeconds)
            && MustSucceedForCutover.ValueEquals(other.MustSucceedForCutover)
            && Parameters.ValueEquals(other.Parameters)
            && ExternalParameters.ValueEquals(other.ExternalParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionName);
        hash.AddValue(SsmDocumentName);
        hash.AddValue(TimeoutSeconds);
        hash.AddValue(MustSucceedForCutover);
        hash.AddValue(Parameters);
        hash.AddValue(ExternalParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
