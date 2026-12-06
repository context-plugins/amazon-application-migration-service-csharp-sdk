using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the GetNetworkMigrationMapperSegmentConstruct operation.
/// </summary>
public sealed record GetNetworkMigrationMapperSegmentConstructRequest
{
    public NetworkMigrationGetNetworkMigrationMapperSegmentConstructRequest? Body { get; init; }
}
