using System.Collections.Generic;

namespace AmazonApplicationMigrationService.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// Untag resource by ARN.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// Untag resource by Keys.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
