using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the DeleteNetworkMigrationDefinition operation.
/// </summary>
public sealed record DeleteNetworkMigrationDefinitionRequest
{
    public NetworkMigrationDeleteNetworkMigrationDefinitionRequest? Body { get; init; }
}
