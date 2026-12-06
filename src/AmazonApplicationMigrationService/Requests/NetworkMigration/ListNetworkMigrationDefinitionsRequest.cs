using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationDefinitions operation.
/// </summary>
public sealed record ListNetworkMigrationDefinitionsRequest
{
    public NetworkMigrationListNetworkMigrationDefinitionsRequest? Body { get; init; }
}
