using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the StartImportFileEnrichment operation.
/// </summary>
public sealed record StartImportFileEnrichmentRequest
{
    public NetworkMigrationStartImportFileEnrichmentRequest? Body { get; init; }
}
