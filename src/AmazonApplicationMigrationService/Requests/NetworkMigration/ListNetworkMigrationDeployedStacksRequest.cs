using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationDeployedStacks operation.
/// </summary>
public sealed record ListNetworkMigrationDeployedStacksRequest
{
    public NetworkMigrationListNetworkMigrationDeployedStacksRequest? Body { get; init; }
}
