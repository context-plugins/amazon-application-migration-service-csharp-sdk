using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record StorageConfiguration
{
    /// <summary>
    /// Storage configuration storage type.
    /// </summary>
    [JsonPropertyName("storageType")]
    public required string StorageType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fsxOntapConfiguration")]
    public FsxOntapConfiguration? FsxOntapConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
