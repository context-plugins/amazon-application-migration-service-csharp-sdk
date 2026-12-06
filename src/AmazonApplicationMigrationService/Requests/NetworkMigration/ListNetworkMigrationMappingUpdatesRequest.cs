using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationMappingUpdates operation.
/// </summary>
public sealed record ListNetworkMigrationMappingUpdatesRequest
{
    public NetworkMigrationListNetworkMigrationMappingUpdatesRequest? Body { get; init; }
}
