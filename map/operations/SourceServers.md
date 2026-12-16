<!-- Generated file — do not edit; regenerated with the SDK. -->

# SourceServers — operations

Accessor: `client.SourceServers` · Source: `src/AmazonApplicationMigrationService/Api/SourceServers.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSourceServer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSourceServer(DeleteSourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteSourceServerError>> DeleteSourceServerAsResult(DeleteSourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSourceServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSourceServerOperationRequest` | `src/AmazonApplicationMigrationService/Requests/SourceServers/DeleteSourceServerOperationRequest.cs` |
| `DeleteSourceServerRequest` | `src/AmazonApplicationMigrationService/Models/DeleteSourceServerRequest.cs` |
| `DeleteSourceServerError` | `src/AmazonApplicationMigrationService/Errors/DeleteSourceServerError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### DescribeSourceServers

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSourceServers(DescribeSourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeSourceServersResponse`
- **Result**: `Task<ApiResult<DescribeSourceServersResponse, DescribeSourceServersError>> DescribeSourceServersAsResult(DescribeSourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSourceServersError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSourceServersOperationRequest` | `src/AmazonApplicationMigrationService/Requests/SourceServers/DescribeSourceServersOperationRequest.cs` |
| `DescribeSourceServersRequest` | `src/AmazonApplicationMigrationService/Models/DescribeSourceServersRequest.cs` |
| `DescribeSourceServersResponse` | `src/AmazonApplicationMigrationService/Models/DescribeSourceServersResponse.cs` |
| `DescribeSourceServersError` | `src/AmazonApplicationMigrationService/Errors/DescribeSourceServersError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### DisconnectFromService

- **Auth**: `options.Sigv4`
- **Signature**: `DisconnectFromService(DisconnectFromServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, DisconnectFromServiceError>> DisconnectFromServiceAsResult(DisconnectFromServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisconnectFromServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisconnectFromServiceOperationRequest` | `src/AmazonApplicationMigrationService/Requests/SourceServers/DisconnectFromServiceOperationRequest.cs` |
| `DisconnectFromServiceRequest` | `src/AmazonApplicationMigrationService/Models/DisconnectFromServiceRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `DisconnectFromServiceError` | `src/AmazonApplicationMigrationService/Errors/DisconnectFromServiceError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### InitializeService

- **Auth**: `options.Sigv4`
- **Signature**: `InitializeService(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, InitializeServiceError>> InitializeServiceAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InitializeServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InitializeServiceError` | `src/AmazonApplicationMigrationService/Errors/InitializeServiceError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |

### MarkAsArchived

- **Auth**: `options.Sigv4`
- **Signature**: `MarkAsArchived(MarkAsArchivedOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, MarkAsArchivedError>> MarkAsArchivedAsResult(MarkAsArchivedOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MarkAsArchivedError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MarkAsArchivedOperationRequest` | `src/AmazonApplicationMigrationService/Requests/SourceServers/MarkAsArchivedOperationRequest.cs` |
| `MarkAsArchivedRequest` | `src/AmazonApplicationMigrationService/Models/MarkAsArchivedRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `MarkAsArchivedError` | `src/AmazonApplicationMigrationService/Errors/MarkAsArchivedError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

