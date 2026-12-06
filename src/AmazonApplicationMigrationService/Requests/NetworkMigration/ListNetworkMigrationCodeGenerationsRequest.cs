using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationCodeGenerations operation.
/// </summary>
public sealed record ListNetworkMigrationCodeGenerationsRequest
{
    public NetworkMigrationListNetworkMigrationCodeGenerationsRequest? Body { get; init; }
}
