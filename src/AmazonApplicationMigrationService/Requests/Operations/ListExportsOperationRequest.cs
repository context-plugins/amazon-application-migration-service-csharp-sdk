using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the ListExports operation.
/// </summary>
public sealed record ListExportsOperationRequest
{
    public ListExportsRequest? Body { get; init; }
}
