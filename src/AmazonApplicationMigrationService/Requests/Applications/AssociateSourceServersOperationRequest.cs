using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Applications;

/// <summary>
/// The inputs of the AssociateSourceServers operation.
/// </summary>
public sealed record AssociateSourceServersOperationRequest
{
    public AssociateSourceServersRequest? Body { get; init; }
}
