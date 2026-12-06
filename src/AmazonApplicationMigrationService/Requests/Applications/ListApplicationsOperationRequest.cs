using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Applications;

/// <summary>
/// The inputs of the ListApplications operation.
/// </summary>
public sealed record ListApplicationsOperationRequest
{
    public ListApplicationsRequest? Body { get; init; }
}
