using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Jobs;

/// <summary>
/// The inputs of the StartCutover operation.
/// </summary>
public sealed record StartCutoverOperationRequest
{
    public StartCutoverRequest? Body { get; init; }
}
