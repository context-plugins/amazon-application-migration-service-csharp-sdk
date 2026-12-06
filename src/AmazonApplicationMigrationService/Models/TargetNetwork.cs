using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record TargetNetwork
{
    /// <summary>
    /// The network topology type for the target environment.
    /// </summary>
    [JsonPropertyName("topology")]
    public required string Topology
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CIDR block for inbound traffic in the target network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboundCidr")]
    public string? InboundCidr { get; init; }

    /// <summary>
    /// The CIDR block for outbound traffic in the target network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outboundCidr")]
    public string? OutboundCidr { get; init; }

    /// <summary>
    /// The CIDR block for inspection traffic in the target network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inspectionCidr")]
    public string? InspectionCidr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
