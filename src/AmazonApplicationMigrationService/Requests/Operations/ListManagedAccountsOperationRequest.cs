using AmazonApplicationMigrationService.Models;

namespace AmazonApplicationMigrationService.Requests.Operations;

/// <summary>
/// The inputs of the ListManagedAccounts operation.
/// </summary>
public sealed record ListManagedAccountsOperationRequest
{
    public ListManagedAccountsRequest? Body { get; init; }
}
