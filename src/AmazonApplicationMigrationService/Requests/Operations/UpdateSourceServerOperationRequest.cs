using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the UpdateSourceServer operation.
/// </summary>
public sealed record UpdateSourceServerOperationRequest
{
    public UpdateSourceServerRequest? Body { get; init; }
}
