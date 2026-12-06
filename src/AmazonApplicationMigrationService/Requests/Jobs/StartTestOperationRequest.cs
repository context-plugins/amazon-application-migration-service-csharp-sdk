using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Jobs;

/// <summary>
/// The inputs of the StartTest operation.
/// </summary>
public sealed record StartTestOperationRequest
{
    public StartTestRequest? Body { get; init; }
}
