using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteConnector operation.
/// </summary>
public sealed record DeleteConnectorOperationRequest
{
    public DeleteConnectorRequest? Body { get; init; }
}
