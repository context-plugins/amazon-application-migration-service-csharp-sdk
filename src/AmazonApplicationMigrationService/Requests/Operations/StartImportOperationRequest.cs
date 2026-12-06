using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the StartImport operation.
/// </summary>
public sealed record StartImportOperationRequest
{
    public StartImportRequest? Body { get; init; }
}
