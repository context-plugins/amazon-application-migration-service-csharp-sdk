using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationCodeGenerationSegments operation.
/// </summary>
public sealed record ListNetworkMigrationCodeGenerationSegmentsRequest
{
    public NetworkMigrationListNetworkMigrationCodeGenerationSegmentsRequest? Body { get; init; }
}
