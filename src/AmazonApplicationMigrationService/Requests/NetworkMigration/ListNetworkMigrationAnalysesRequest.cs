using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationAnalyses operation.
/// </summary>
public sealed record ListNetworkMigrationAnalysesRequest
{
    public NetworkMigrationListNetworkMigrationAnalysesRequest? Body { get; init; }
}
