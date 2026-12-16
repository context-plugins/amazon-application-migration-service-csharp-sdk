<!-- Generated file — do not edit; regenerated with the SDK. -->

# LifecycleHooks — operations

Accessor: `client.LifecycleHooks` · Source: `src/AmazonApplicationMigrationService/Api/LifecycleHooks.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListSourceServerActions

- **Auth**: `options.Sigv4`
- **Signature**: `ListSourceServerActions(ListSourceServerActionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListSourceServerActionsResponse`
- **Result**: `Task<ApiResult<ListSourceServerActionsResponse, ListSourceServerActionsError>> ListSourceServerActionsAsResult(ListSourceServerActionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSourceServerActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSourceServerActionsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/LifecycleHooks/ListSourceServerActionsOperationRequest.cs` |
| `ListSourceServerActionsRequest` | `src/AmazonApplicationMigrationService/Models/ListSourceServerActionsRequest.cs` |
| `ListSourceServerActionsResponse` | `src/AmazonApplicationMigrationService/Models/ListSourceServerActionsResponse.cs` |
| `ListSourceServerActionsError` | `src/AmazonApplicationMigrationService/Errors/ListSourceServerActionsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### ListTemplateActions

- **Auth**: `options.Sigv4`
- **Signature**: `ListTemplateActions(ListTemplateActionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListTemplateActionsResponse`
- **Result**: `Task<ApiResult<ListTemplateActionsResponse, ListTemplateActionsError>> ListTemplateActionsAsResult(ListTemplateActionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTemplateActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTemplateActionsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/LifecycleHooks/ListTemplateActionsOperationRequest.cs` |
| `ListTemplateActionsRequest` | `src/AmazonApplicationMigrationService/Models/ListTemplateActionsRequest.cs` |
| `ListTemplateActionsResponse` | `src/AmazonApplicationMigrationService/Models/ListTemplateActionsResponse.cs` |
| `ListTemplateActionsError` | `src/AmazonApplicationMigrationService/Errors/ListTemplateActionsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

