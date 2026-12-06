using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationExecutions operation.
/// </summary>
public sealed record ListNetworkMigrationExecutionsRequest
{
    public NetworkMigrationListNetworkMigrationExecutionsRequest? Body { get; init; }
}
