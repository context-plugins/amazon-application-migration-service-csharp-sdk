using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.LifecycleHooks;

/// <summary>
/// The inputs of the ListSourceServerActions operation.
/// </summary>
public sealed record ListSourceServerActionsOperationRequest
{
    public ListSourceServerActionsRequest? Body { get; init; }
}
