using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Replication;

/// <summary>
/// The inputs of the UpdateReplicationConfigurationTemplate operation.
/// </summary>
public sealed record UpdateReplicationConfigurationTemplateOperationRequest
{
    public UpdateReplicationConfigurationTemplateRequest? Body { get; init; }
}
