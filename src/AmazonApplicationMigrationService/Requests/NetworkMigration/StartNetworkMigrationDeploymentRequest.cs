using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the StartNetworkMigrationDeployment operation.
/// </summary>
public sealed record StartNetworkMigrationDeploymentRequest
{
    public NetworkMigrationStartNetworkMigrationDeploymentRequest? Body { get; init; }
}
