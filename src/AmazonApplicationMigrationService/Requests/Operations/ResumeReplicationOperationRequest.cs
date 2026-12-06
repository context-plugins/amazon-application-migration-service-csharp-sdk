using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the ResumeReplication operation.
/// </summary>
public sealed record ResumeReplicationOperationRequest
{
    public ResumeReplicationRequest? Body { get; init; }
}
