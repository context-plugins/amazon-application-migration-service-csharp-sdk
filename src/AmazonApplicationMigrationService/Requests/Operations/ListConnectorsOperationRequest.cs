using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the ListConnectors operation.
/// </summary>
public sealed record ListConnectorsOperationRequest
{
    public ListConnectorsRequest? Body { get; init; }
}
