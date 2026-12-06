using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the RemoveTemplateAction operation.
/// </summary>
public sealed record RemoveTemplateActionOperationRequest
{
    public RemoveTemplateActionRequest? Body { get; init; }
}
