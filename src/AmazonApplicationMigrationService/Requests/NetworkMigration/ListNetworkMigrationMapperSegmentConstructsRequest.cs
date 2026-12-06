using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationMapperSegmentConstructs operation.
/// </summary>
public sealed record ListNetworkMigrationMapperSegmentConstructsRequest
{
    public NetworkMigrationListNetworkMigrationMapperSegmentConstructsRequest? Body { get; init; }
}
