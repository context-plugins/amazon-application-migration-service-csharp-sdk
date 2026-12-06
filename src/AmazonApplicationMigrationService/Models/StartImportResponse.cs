using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record StartImportResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importTask")]
    public ImportTask? ImportTask { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
