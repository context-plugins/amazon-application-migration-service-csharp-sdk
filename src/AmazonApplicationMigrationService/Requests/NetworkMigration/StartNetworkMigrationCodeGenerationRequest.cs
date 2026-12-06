using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.NetworkMigration;

/// <summary>
/// The inputs of the StartNetworkMigrationCodeGeneration operation.
/// </summary>
public sealed record StartNetworkMigrationCodeGenerationRequest
{
    public NetworkMigrationStartNetworkMigrationCodeGenerationRequest? Body { get; init; }
}
