using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Launch;

/// <summary>
/// The inputs of the CreateLaunchConfigurationTemplate operation.
/// </summary>
public sealed record CreateLaunchConfigurationTemplateOperationRequest
{
    public CreateLaunchConfigurationTemplateRequest? Body { get; init; }
}
