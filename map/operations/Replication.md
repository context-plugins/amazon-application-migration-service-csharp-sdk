<!-- Generated file — do not edit; regenerated with the SDK. -->

# Replication — operations

Accessor: `client.Replication` · Source: `src/AmazonApplicationMigrationService/Api/Replication.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReplicationConfigurationTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicationConfigurationTemplate(CreateReplicationConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ReplicationConfigurationTemplate`
- **Result**: `Task<ApiResult<ReplicationConfigurationTemplate, CreateReplicationConfigurationTemplateError>> CreateReplicationConfigurationTemplateAsResult(CreateReplicationConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReplicationConfigurationTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicationConfigurationTemplateOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Replication/CreateReplicationConfigurationTemplateOperationRequest.cs` |
| `CreateReplicationConfigurationTemplateRequest` | `src/AmazonApplicationMigrationService/Models/CreateReplicationConfigurationTemplateRequest.cs` |
| `ReplicationConfigurationTemplate` | `src/AmazonApplicationMigrationService/Models/ReplicationConfigurationTemplate.cs` |
| `CreateReplicationConfigurationTemplateError` | `src/AmazonApplicationMigrationService/Errors/CreateReplicationConfigurationTemplateError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |

### DeleteReplicationConfigurationTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicationConfigurationTemplate(DeleteReplicationConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteReplicationConfigurationTemplateError>> DeleteReplicationConfigurationTemplateAsResult(DeleteReplicationConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicationConfigurationTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicationConfigurationTemplateOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Replication/DeleteReplicationConfigurationTemplateOperationRequest.cs` |
| `DeleteReplicationConfigurationTemplateRequest` | `src/AmazonApplicationMigrationService/Models/DeleteReplicationConfigurationTemplateRequest.cs` |
| `DeleteReplicationConfigurationTemplateError` | `src/AmazonApplicationMigrationService/Errors/DeleteReplicationConfigurationTemplateError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### DescribeReplicationConfigurationTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationConfigurationTemplates(DescribeReplicationConfigurationTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeReplicationConfigurationTemplatesResponse`
- **Result**: `Task<ApiResult<DescribeReplicationConfigurationTemplatesResponse, DescribeReplicationConfigurationTemplatesError>> DescribeReplicationConfigurationTemplatesAsResult(DescribeReplicationConfigurationTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationConfigurationTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationConfigurationTemplatesOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Replication/DescribeReplicationConfigurationTemplatesOperationRequest.cs` |
| `DescribeReplicationConfigurationTemplatesRequest` | `src/AmazonApplicationMigrationService/Models/DescribeReplicationConfigurationTemplatesRequest.cs` |
| `DescribeReplicationConfigurationTemplatesResponse` | `src/AmazonApplicationMigrationService/Models/DescribeReplicationConfigurationTemplatesResponse.cs` |
| `DescribeReplicationConfigurationTemplatesError` | `src/AmazonApplicationMigrationService/Errors/DescribeReplicationConfigurationTemplatesError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### GetReplicationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetReplicationConfiguration(GetReplicationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ReplicationConfiguration`
- **Result**: `Task<ApiResult<ReplicationConfiguration, GetReplicationConfigurationError>> GetReplicationConfigurationAsResult(GetReplicationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReplicationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReplicationConfigurationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Replication/GetReplicationConfigurationOperationRequest.cs` |
| `GetReplicationConfigurationRequest` | `src/AmazonApplicationMigrationService/Models/GetReplicationConfigurationRequest.cs` |
| `ReplicationConfiguration` | `src/AmazonApplicationMigrationService/Models/ReplicationConfiguration.cs` |
| `GetReplicationConfigurationError` | `src/AmazonApplicationMigrationService/Errors/GetReplicationConfigurationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### RetryDataReplication

- **Auth**: `options.Sigv4`
- **Signature**: `RetryDataReplication(RetryDataReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, RetryDataReplicationError>> RetryDataReplicationAsResult(RetryDataReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetryDataReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetryDataReplicationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Replication/RetryDataReplicationOperationRequest.cs` |
| `RetryDataReplicationRequest` | `src/AmazonApplicationMigrationService/Models/RetryDataReplicationRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `RetryDataReplicationError` | `src/AmazonApplicationMigrationService/Errors/RetryDataReplicationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### UpdateReplicationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateReplicationConfiguration(UpdateReplicationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ReplicationConfiguration`
- **Result**: `Task<ApiResult<ReplicationConfiguration, UpdateReplicationConfigurationError>> UpdateReplicationConfigurationAsResult(UpdateReplicationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateReplicationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateReplicationConfigurationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Replication/UpdateReplicationConfigurationOperationRequest.cs` |
| `UpdateReplicationConfigurationRequest` | `src/AmazonApplicationMigrationService/Models/UpdateReplicationConfigurationRequest.cs` |
| `ReplicationConfiguration` | `src/AmazonApplicationMigrationService/Models/ReplicationConfiguration.cs` |
| `UpdateReplicationConfigurationError` | `src/AmazonApplicationMigrationService/Errors/UpdateReplicationConfigurationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### UpdateReplicationConfigurationTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateReplicationConfigurationTemplate(UpdateReplicationConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ReplicationConfigurationTemplate`
- **Result**: `Task<ApiResult<ReplicationConfigurationTemplate, UpdateReplicationConfigurationTemplateError>> UpdateReplicationConfigurationTemplateAsResult(UpdateReplicationConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateReplicationConfigurationTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateReplicationConfigurationTemplateOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Replication/UpdateReplicationConfigurationTemplateOperationRequest.cs` |
| `UpdateReplicationConfigurationTemplateRequest` | `src/AmazonApplicationMigrationService/Models/UpdateReplicationConfigurationTemplateRequest.cs` |
| `ReplicationConfigurationTemplate` | `src/AmazonApplicationMigrationService/Models/ReplicationConfigurationTemplate.cs` |
| `UpdateReplicationConfigurationTemplateError` | `src/AmazonApplicationMigrationService/Errors/UpdateReplicationConfigurationTemplateError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

