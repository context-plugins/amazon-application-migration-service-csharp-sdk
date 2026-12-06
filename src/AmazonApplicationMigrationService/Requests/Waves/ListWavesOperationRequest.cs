using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Waves;

/// <summary>
/// The inputs of the ListWaves operation.
/// </summary>
public sealed record ListWavesOperationRequest
{
    public ListWavesRequest? Body { get; init; }
}
