using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Jobs;

/// <summary>
/// The inputs of the FinalizeCutover operation.
/// </summary>
public sealed record FinalizeCutoverOperationRequest
{
    public FinalizeCutoverRequest? Body { get; init; }
}
