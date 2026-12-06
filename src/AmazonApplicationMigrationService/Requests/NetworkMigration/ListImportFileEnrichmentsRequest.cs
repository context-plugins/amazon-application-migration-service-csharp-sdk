using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListImportFileEnrichments operation.
/// </summary>
public sealed record ListImportFileEnrichmentsRequest
{
    public NetworkMigrationListImportFileEnrichmentsRequest? Body { get; init; }
}
