using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the UpdateNetworkMigrationMapperSegment operation.
/// </summary>
public sealed record UpdateNetworkMigrationMapperSegmentRequest
{
    public NetworkMigrationUpdateNetworkMigrationMapperSegmentRequest? Body { get; init; }
}
