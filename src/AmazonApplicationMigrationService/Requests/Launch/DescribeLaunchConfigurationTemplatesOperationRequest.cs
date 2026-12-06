using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Launch;

/// <summary>
/// The inputs of the DescribeLaunchConfigurationTemplates operation.
/// </summary>
public sealed record DescribeLaunchConfigurationTemplatesOperationRequest
{
    public DescribeLaunchConfigurationTemplatesRequest? Body { get; init; }
}
