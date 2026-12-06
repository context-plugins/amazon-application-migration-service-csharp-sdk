using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Launch;

/// <summary>
/// The inputs of the UpdateLaunchConfigurationTemplate operation.
/// </summary>
public sealed record UpdateLaunchConfigurationTemplateOperationRequest
{
    public UpdateLaunchConfigurationTemplateRequest? Body { get; init; }
}
