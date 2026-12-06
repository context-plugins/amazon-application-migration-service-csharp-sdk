using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateApplications operation.
/// </summary>
public sealed record DisassociateApplicationsOperationRequest
{
    public DisassociateApplicationsRequest? Body { get; init; }
}
