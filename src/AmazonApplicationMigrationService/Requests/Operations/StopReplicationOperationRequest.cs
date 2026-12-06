using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the StopReplication operation.
/// </summary>
public sealed record StopReplicationOperationRequest
{
    public StopReplicationRequest? Body { get; init; }
}
