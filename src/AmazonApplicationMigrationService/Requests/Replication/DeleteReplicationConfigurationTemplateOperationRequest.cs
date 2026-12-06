using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Replication;

/// <summary>
/// The inputs of the DeleteReplicationConfigurationTemplate operation.
/// </summary>
public sealed record DeleteReplicationConfigurationTemplateOperationRequest
{
    public DeleteReplicationConfigurationTemplateRequest? Body { get; init; }
}
