using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationDeployments operation.
/// </summary>
public sealed record ListNetworkMigrationDeploymentsRequest
{
    public NetworkMigrationListNetworkMigrationDeploymentsRequest? Body { get; init; }
}
