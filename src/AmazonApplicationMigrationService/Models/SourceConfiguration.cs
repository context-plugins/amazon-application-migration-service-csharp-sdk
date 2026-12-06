using System;
using System.Text.Json.Serialization;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService.Models;

public record SourceConfiguration
{
    /// <summary>
    /// The source environment type.
    /// </summary>
    [JsonPropertyName("sourceEnvironment")]
    public required string SourceEnvironment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sourceS3Configuration")]
    public required SourceS3Configuration SourceS3Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
