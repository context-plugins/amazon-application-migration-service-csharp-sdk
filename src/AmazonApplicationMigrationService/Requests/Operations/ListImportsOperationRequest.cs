using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the ListImports operation.
/// </summary>
public sealed record ListImportsOperationRequest
{
    public ListImportsRequest? Body { get; init; }
}
