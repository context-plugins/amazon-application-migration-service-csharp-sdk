using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.SourceServers;

/// <summary>
/// The inputs of the MarkAsArchived operation.
/// </summary>
public sealed record MarkAsArchivedOperationRequest
{
    public MarkAsArchivedRequest? Body { get; init; }
}
