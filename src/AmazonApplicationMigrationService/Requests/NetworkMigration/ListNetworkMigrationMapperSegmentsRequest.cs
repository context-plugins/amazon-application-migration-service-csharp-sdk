using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationMapperSegments operation.
/// </summary>
public sealed record ListNetworkMigrationMapperSegmentsRequest
{
    public NetworkMigrationListNetworkMigrationMapperSegmentsRequest? Body { get; init; }
}
