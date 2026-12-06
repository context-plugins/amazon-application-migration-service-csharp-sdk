using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Launch;

/// <summary>
/// The inputs of the UpdateLaunchConfiguration operation.
/// </summary>
public sealed record UpdateLaunchConfigurationOperationRequest
{
    public UpdateLaunchConfigurationRequest? Body { get; init; }
}
