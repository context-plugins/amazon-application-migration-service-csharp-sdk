using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Waves;

/// <summary>
/// The inputs of the UpdateWave operation.
/// </summary>
public sealed record UpdateWaveOperationRequest
{
    public UpdateWaveRequest? Body { get; init; }
}
