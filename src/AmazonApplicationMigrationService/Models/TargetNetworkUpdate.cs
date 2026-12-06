using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record TargetNetworkUpdate
{
    /// <summary>
    /// The updated network topology type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topology")]
    public string? Topology { get; init; }

    /// <summary>
    /// The updated CIDR block for inbound traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboundCidr")]
    public string? InboundCidr { get; init; }

    /// <summary>
    /// The updated CIDR block for outbound traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outboundCidr")]
    public string? OutboundCidr { get; init; }

    /// <summary>
    /// The updated CIDR block for inspection traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inspectionCidr")]
    public string? InspectionCidr { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
