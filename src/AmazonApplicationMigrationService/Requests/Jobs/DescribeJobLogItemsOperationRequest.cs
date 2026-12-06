using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Jobs;

/// <summary>
/// The inputs of the DescribeJobLogItems operation.
/// </summary>
public sealed record DescribeJobLogItemsOperationRequest
{
    public DescribeJobLogItemsRequest? Body { get; init; }
}
