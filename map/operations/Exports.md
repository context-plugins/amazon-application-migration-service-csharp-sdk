<!-- Generated file — do not edit; regenerated with the SDK. -->

# Exports — operations

Accessor: `client.Exports` · Source: `src/AmazonApplicationMigrationService/Api/Exports.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListExportErrors

- **Auth**: `options.Sigv4`
- **Signature**: `ListExportErrors(ListExportErrorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListExportErrorsResponse`
- **Result**: `Task<ApiResult<ListExportErrorsResponse, ListExportErrorsError>> ListExportErrorsAsResult(ListExportErrorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListExportErrorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExportErrorsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Exports/ListExportErrorsOperationRequest.cs` |
| `ListExportErrorsRequest` | `src/AmazonApplicationMigrationService/Models/ListExportErrorsRequest.cs` |
| `ListExportErrorsResponse` | `src/AmazonApplicationMigrationService/Models/ListExportErrorsResponse.cs` |
| `ListExportErrorsError` | `src/AmazonApplicationMigrationService/Errors/ListExportErrorsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

