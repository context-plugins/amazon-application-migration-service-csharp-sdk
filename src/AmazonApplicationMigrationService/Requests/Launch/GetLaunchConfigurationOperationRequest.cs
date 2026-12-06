using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Launch;

/// <summary>
/// The inputs of the GetLaunchConfiguration operation.
/// </summary>
public sealed record GetLaunchConfigurationOperationRequest
{
    public GetLaunchConfigurationRequest? Body { get; init; }
}
