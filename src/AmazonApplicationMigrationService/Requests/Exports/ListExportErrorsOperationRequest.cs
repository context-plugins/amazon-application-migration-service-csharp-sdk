using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Exports;

/// <summary>
/// The inputs of the ListExportErrors operation.
/// </summary>
public sealed record ListExportErrorsOperationRequest
{
    public ListExportErrorsRequest? Body { get; init; }
}
