<!-- Generated file — do not edit; regenerated with the SDK. -->

# VcenterClients — operations

Accessor: `client.VcenterClients` · Source: `src/AmazonApplicationMigrationService/Api/VcenterClients.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeVcenterClients

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVcenterClients(DescribeVcenterClientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `DescribeVcenterClientsResponse`
- **Result**: `Task<ApiResult<DescribeVcenterClientsResponse, DescribeVcenterClientsError>> DescribeVcenterClientsAsResult(DescribeVcenterClientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeVcenterClientsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeVcenterClientsRequest` | `src/AmazonApplicationMigrationService/Requests/VcenterClients/DescribeVcenterClientsRequest.cs` |
| `DescribeVcenterClientsResponse` | `src/AmazonApplicationMigrationService/Models/DescribeVcenterClientsResponse.cs` |
| `DescribeVcenterClientsError` | `src/AmazonApplicationMigrationService/Errors/DescribeVcenterClientsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

