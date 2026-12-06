using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the PauseReplication operation.
/// </summary>
public sealed record PauseReplicationOperationRequest
{
    public PauseReplicationRequest? Body { get; init; }
}
