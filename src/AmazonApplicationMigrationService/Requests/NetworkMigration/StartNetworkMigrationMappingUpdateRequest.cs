using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the StartNetworkMigrationMappingUpdate operation.
/// </summary>
public sealed record StartNetworkMigrationMappingUpdateRequest
{
    public NetworkMigrationStartNetworkMigrationMappingUpdateRequest? Body { get; init; }
}
