using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the StartExport operation.
/// </summary>
public sealed record StartExportOperationRequest
{
    public StartExportRequest? Body { get; init; }
}
