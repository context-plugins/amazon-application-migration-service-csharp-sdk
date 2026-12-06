using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the DeleteVcenterClient operation.
/// </summary>
public sealed record DeleteVcenterClientOperationRequest
{
    public DeleteVcenterClientRequest? Body { get; init; }
}
