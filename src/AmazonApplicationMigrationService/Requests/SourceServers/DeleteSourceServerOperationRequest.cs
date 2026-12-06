using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.SourceServers;

/// <summary>
/// The inputs of the DeleteSourceServer operation.
/// </summary>
public sealed record DeleteSourceServerOperationRequest
{
    public DeleteSourceServerRequest? Body { get; init; }
}
