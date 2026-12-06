using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Waves;

/// <summary>
/// The inputs of the AssociateApplications operation.
/// </summary>
public sealed record AssociateApplicationsOperationRequest
{
    public AssociateApplicationsRequest? Body { get; init; }
}
