using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the UnarchiveWave operation.
/// </summary>
public sealed record UnarchiveWaveOperationRequest
{
    public UnarchiveWaveRequest? Body { get; init; }
}
