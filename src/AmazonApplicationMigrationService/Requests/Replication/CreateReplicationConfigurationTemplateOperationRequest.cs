using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Replication;

/// <summary>
/// The inputs of the CreateReplicationConfigurationTemplate operation.
/// </summary>
public sealed record CreateReplicationConfigurationTemplateOperationRequest
{
    public CreateReplicationConfigurationTemplateRequest? Body { get; init; }
}
