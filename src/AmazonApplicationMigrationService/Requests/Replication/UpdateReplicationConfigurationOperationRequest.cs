using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Replication;

/// <summary>
/// The inputs of the UpdateReplicationConfiguration operation.
/// </summary>
public sealed record UpdateReplicationConfigurationOperationRequest
{
    public UpdateReplicationConfigurationRequest? Body { get; init; }
}
