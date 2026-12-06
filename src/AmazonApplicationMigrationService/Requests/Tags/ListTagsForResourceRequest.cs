namespace AmazonApplicationMigrationService.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// List tags for resource request by ARN.
    /// </summary>
    public required string ResourceArn { get; init; }
}
