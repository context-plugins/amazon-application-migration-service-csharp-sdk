using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Waves;

/// <summary>
/// The inputs of the CreateWave operation.
/// </summary>
public sealed record CreateWaveOperationRequest
{
    public CreateWaveRequest? Body { get; init; }
}
