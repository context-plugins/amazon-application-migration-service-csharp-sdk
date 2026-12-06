using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the StartReplication operation.
/// </summary>
public sealed record StartReplicationOperationRequest
{
    public StartReplicationRequest? Body { get; init; }
}
