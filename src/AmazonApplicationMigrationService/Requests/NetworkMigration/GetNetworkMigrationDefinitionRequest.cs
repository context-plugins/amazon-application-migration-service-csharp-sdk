using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the GetNetworkMigrationDefinition operation.
/// </summary>
public sealed record GetNetworkMigrationDefinitionRequest
{
    public NetworkMigrationGetNetworkMigrationDefinitionRequest? Body { get; init; }
}
