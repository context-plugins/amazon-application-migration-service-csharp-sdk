using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Launch;

/// <summary>
/// The inputs of the DeleteLaunchConfigurationTemplate operation.
/// </summary>
public sealed record DeleteLaunchConfigurationTemplateOperationRequest
{
    public DeleteLaunchConfigurationTemplateRequest? Body { get; init; }
}
