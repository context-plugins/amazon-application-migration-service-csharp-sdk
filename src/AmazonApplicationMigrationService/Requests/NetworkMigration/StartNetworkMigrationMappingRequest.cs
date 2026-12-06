using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the StartNetworkMigrationMapping operation.
/// </summary>
public sealed record StartNetworkMigrationMappingRequest
{
    public NetworkMigrationStartNetworkMigrationMappingRequest? Body { get; init; }
}
