using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Jobs;

/// <summary>
/// The inputs of the DescribeJobs operation.
/// </summary>
public sealed record DescribeJobsOperationRequest
{
    public DescribeJobsRequest? Body { get; init; }
}
