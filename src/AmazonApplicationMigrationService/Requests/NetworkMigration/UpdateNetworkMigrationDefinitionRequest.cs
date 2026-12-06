using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the UpdateNetworkMigrationDefinition operation.
/// </summary>
public sealed record UpdateNetworkMigrationDefinitionRequest
{
    public NetworkMigrationUpdateNetworkMigrationDefinitionRequest? Body { get; init; }
}
