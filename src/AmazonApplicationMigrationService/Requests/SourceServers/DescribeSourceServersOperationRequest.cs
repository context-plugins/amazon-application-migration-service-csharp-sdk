using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.SourceServers;

/// <summary>
/// The inputs of the DescribeSourceServers operation.
/// </summary>
public sealed record DescribeSourceServersOperationRequest
{
    public DescribeSourceServersRequest? Body { get; init; }
}
