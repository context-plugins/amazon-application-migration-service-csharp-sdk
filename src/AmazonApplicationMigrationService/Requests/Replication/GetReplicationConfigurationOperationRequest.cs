using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Replication;

/// <summary>
/// The inputs of the GetReplicationConfiguration operation.
/// </summary>
public sealed record GetReplicationConfigurationOperationRequest
{
    public GetReplicationConfigurationRequest? Body { get; init; }
}
