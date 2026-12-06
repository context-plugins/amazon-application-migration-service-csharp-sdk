using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteJob operation.
/// </summary>
public sealed record DeleteJobOperationRequest
{
    public DeleteJobRequest? Body { get; init; }
}
