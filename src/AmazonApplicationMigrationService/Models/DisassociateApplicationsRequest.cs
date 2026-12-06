using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Extensions;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record DisassociateApplicationsRequest
{
    /// <summary>
    /// Wave ID.
    /// </summary>
    [JsonPropertyName("waveID")]
    public required string WaveId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Application IDs list.
    /// </summary>
    [JsonPropertyName("applicationIDs")]
    public required IReadOnlyList<string> ApplicationIDs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountID")]
    public string? AccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisassociateApplicationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WaveId.ValueEquals(other.WaveId)
            && ApplicationIDs.ValueEquals(other.ApplicationIDs)
            && AccountId.ValueEquals(other.AccountId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WaveId);
        hash.AddValue(ApplicationIDs);
        hash.AddValue(AccountId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
