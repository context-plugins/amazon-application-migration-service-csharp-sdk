using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.SourceServers;

/// <summary>
/// The inputs of the DisconnectFromService operation.
/// </summary>
public sealed record DisconnectFromServiceOperationRequest
{
    public DisconnectFromServiceRequest? Body { get; init; }
}
