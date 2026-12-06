namespace AmazonApplicationMigrationService.Requests.VcenterClients;

/// <summary>
/// The inputs of the DescribeVcenterClients operation.
/// </summary>
public sealed record DescribeVcenterClientsRequest
{
    /// <summary>
    /// Maximum results to be returned in DescribeVcenterClients.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next pagination token to be provided for DescribeVcenterClients.
    /// </summary>
    public string? NextToken { get; init; }
}
