using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the PutSourceServerAction operation.
/// </summary>
public sealed record PutSourceServerActionOperationRequest
{
    public PutSourceServerActionRequest? Body { get; init; }
}
