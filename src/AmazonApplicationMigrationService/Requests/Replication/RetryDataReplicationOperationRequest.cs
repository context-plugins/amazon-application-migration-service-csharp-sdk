using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Replication;

/// <summary>
/// The inputs of the RetryDataReplication operation.
/// </summary>
public sealed record RetryDataReplicationOperationRequest
{
    public RetryDataReplicationRequest? Body { get; init; }
}
