<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonApplicationMigrationService/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonApplicationMigrationService/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonApplicationMigrationService/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonApplicationMigrationService/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonApplicationMigrationService/Models/InternalServerException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonApplicationMigrationService/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonApplicationMigrationService/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonApplicationMigrationService/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonApplicationMigrationService/Models/InternalServerException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonApplicationMigrationService/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonApplicationMigrationService/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonApplicationMigrationService/Models/InternalServerException.cs` |

