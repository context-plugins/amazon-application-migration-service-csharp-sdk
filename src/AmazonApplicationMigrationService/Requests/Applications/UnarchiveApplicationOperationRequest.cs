using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Applications;

/// <summary>
/// The inputs of the UnarchiveApplication operation.
/// </summary>
public sealed record UnarchiveApplicationOperationRequest
{
    public UnarchiveApplicationRequest? Body { get; init; }
}
