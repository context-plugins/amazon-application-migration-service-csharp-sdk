using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the CreateConnector operation.
/// </summary>
public sealed record CreateConnectorOperationRequest
{
    public CreateConnectorRequest? Body { get; init; }
}
