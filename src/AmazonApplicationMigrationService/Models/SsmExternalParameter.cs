using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record SsmExternalParameter
{
    /// <summary>
    /// AWS Systems Manager Document external parameters dynamic path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicPath")]
    public string? DynamicPath { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
