using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Waves;

/// <summary>
/// The inputs of the DeleteWave operation.
/// </summary>
public sealed record DeleteWaveOperationRequest
{
    public DeleteWaveRequest? Body { get; init; }
}
