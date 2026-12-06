using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the PutTemplateAction operation.
/// </summary>
public sealed record PutTemplateActionOperationRequest
{
    public PutTemplateActionRequest? Body { get; init; }
}
