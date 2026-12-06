using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Applications;

/// <summary>
/// The inputs of the DisassociateSourceServers operation.
/// </summary>
public sealed record DisassociateSourceServersOperationRequest
{
    public DisassociateSourceServersRequest? Body { get; init; }
}
