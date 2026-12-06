using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Replication;

/// <summary>
/// The inputs of the DescribeReplicationConfigurationTemplates operation.
/// </summary>
public sealed record DescribeReplicationConfigurationTemplatesOperationRequest
{
    public DescribeReplicationConfigurationTemplatesRequest? Body { get; init; }
}
