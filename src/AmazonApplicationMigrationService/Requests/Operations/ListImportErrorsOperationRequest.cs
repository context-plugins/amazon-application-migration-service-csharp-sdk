using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the ListImportErrors operation.
/// </summary>
public sealed record ListImportErrorsOperationRequest
{
    public ListImportErrorsRequest? Body { get; init; }
}
