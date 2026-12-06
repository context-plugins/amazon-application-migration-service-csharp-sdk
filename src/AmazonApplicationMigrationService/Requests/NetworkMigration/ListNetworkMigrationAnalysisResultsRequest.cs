using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the ListNetworkMigrationAnalysisResults operation.
/// </summary>
public sealed record ListNetworkMigrationAnalysisResultsRequest
{
    public NetworkMigrationListNetworkMigrationAnalysisResultsRequest? Body { get; init; }
}
