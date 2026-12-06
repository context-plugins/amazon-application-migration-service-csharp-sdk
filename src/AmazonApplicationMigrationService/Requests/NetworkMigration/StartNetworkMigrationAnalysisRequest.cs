using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the StartNetworkMigrationAnalysis operation.
/// </summary>
public sealed record StartNetworkMigrationAnalysisRequest
{
    public NetworkMigrationStartNetworkMigrationAnalysisRequest? Body { get; init; }
}
