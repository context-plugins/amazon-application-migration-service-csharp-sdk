using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the CreateNetworkMigrationDefinition operation.
/// </summary>
public sealed record CreateNetworkMigrationDefinitionRequest
{
    public NetworkMigrationCreateNetworkMigrationDefinitionRequest? Body { get; init; }
}
