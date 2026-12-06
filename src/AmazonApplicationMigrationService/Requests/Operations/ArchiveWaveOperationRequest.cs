using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the ArchiveWave operation.
/// </summary>
public sealed record ArchiveWaveOperationRequest
{
    public ArchiveWaveRequest? Body { get; init; }
}
