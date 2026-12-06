using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Applications;

/// <summary>
/// The inputs of the ArchiveApplication operation.
/// </summary>
public sealed record ArchiveApplicationOperationRequest
{
    public ArchiveApplicationRequest? Body { get; init; }
}
