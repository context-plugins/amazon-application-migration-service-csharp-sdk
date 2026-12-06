using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record ConflictExceptionError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("code")]
    public string? Code { get; init; }

    /// <summary>
    /// A conflict occurred when prompting for the Resource ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// A conflict occurred when prompting for resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// Conflict Exception specific errors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<ErrorDetails>? Errors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConflictExceptionError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Message.ValueEquals(other.Message)
            && Code.ValueEquals(other.Code)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceType.ValueEquals(other.ResourceType)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Message);
        hash.AddValue(Code);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceType);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
