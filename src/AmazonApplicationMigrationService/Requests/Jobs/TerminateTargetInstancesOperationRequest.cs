using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Jobs;

/// <summary>
/// The inputs of the TerminateTargetInstances operation.
/// </summary>
public sealed record TerminateTargetInstancesOperationRequest
{
    public TerminateTargetInstancesRequest? Body { get; init; }
}
