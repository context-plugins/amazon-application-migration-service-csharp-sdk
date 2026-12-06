using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the RemoveSourceServerAction operation.
/// </summary>
public sealed record RemoveSourceServerActionOperationRequest
{
    public RemoveSourceServerActionRequest? Body { get; init; }
}
