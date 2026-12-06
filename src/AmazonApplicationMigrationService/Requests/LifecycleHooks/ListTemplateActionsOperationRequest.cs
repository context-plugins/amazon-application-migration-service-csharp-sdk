using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.LifecycleHooks;

/// <summary>
/// The inputs of the ListTemplateActions operation.
/// </summary>
public sealed record ListTemplateActionsOperationRequest
{
    public ListTemplateActionsRequest? Body { get; init; }
}
