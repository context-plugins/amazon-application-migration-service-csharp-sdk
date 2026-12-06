using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationMappings operation.
/// </summary>
public sealed record ListNetworkMigrationMappingsRequest
{
    public NetworkMigrationListNetworkMigrationMappingsRequest? Body { get; init; }
}
