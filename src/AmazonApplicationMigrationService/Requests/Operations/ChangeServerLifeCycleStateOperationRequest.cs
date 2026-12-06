using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the ChangeServerLifeCycleState operation.
/// </summary>
public sealed record ChangeServerLifeCycleStateOperationRequest
{
    public ChangeServerLifeCycleStateRequest? Body { get; init; }
}
