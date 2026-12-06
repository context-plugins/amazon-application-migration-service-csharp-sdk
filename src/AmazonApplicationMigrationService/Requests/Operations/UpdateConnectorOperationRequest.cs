using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the UpdateConnector operation.
/// </summary>
public sealed record UpdateConnectorOperationRequest
{
    public UpdateConnectorRequest? Body { get; init; }
}
