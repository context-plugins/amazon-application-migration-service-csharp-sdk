using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the UpdateSourceServerReplicationType operation.
/// </summary>
public sealed record UpdateSourceServerReplicationTypeOperationRequest
{
    public UpdateSourceServerReplicationTypeRequest? Body { get; init; }
}
