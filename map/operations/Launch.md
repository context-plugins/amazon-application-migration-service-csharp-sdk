<!-- Generated file — do not edit; regenerated with the SDK. -->

# Launch — operations

Accessor: `client.Launch` · Source: `src/AmazonApplicationMigrationService/Api/Launch.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLaunchConfigurationTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLaunchConfigurationTemplate(CreateLaunchConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `LaunchConfigurationTemplate`
- **Result**: `Task<ApiResult<LaunchConfigurationTemplate, CreateLaunchConfigurationTemplateError>> CreateLaunchConfigurationTemplateAsResult(CreateLaunchConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLaunchConfigurationTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLaunchConfigurationTemplateOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Launch/CreateLaunchConfigurationTemplateOperationRequest.cs` |
| `CreateLaunchConfigurationTemplateRequest` | `src/AmazonApplicationMigrationService/Models/CreateLaunchConfigurationTemplateRequest.cs` |
| `LaunchConfigurationTemplate` | `src/AmazonApplicationMigrationService/Models/LaunchConfigurationTemplate.cs` |
| `CreateLaunchConfigurationTemplateError` | `src/AmazonApplicationMigrationService/Errors/CreateLaunchConfigurationTemplateError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |

### DeleteLaunchConfigurationTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLaunchConfigurationTemplate(DeleteLaunchConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLaunchConfigurationTemplateError>> DeleteLaunchConfigurationTemplateAsResult(DeleteLaunchConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLaunchConfigurationTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLaunchConfigurationTemplateOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Launch/DeleteLaunchConfigurationTemplateOperationRequest.cs` |
| `DeleteLaunchConfigurationTemplateRequest` | `src/AmazonApplicationMigrationService/Models/DeleteLaunchConfigurationTemplateRequest.cs` |
| `DeleteLaunchConfigurationTemplateError` | `src/AmazonApplicationMigrationService/Errors/DeleteLaunchConfigurationTemplateError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### DescribeLaunchConfigurationTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLaunchConfigurationTemplates(DescribeLaunchConfigurationTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeLaunchConfigurationTemplatesResponse`
- **Result**: `Task<ApiResult<DescribeLaunchConfigurationTemplatesResponse, DescribeLaunchConfigurationTemplatesError>> DescribeLaunchConfigurationTemplatesAsResult(DescribeLaunchConfigurationTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLaunchConfigurationTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLaunchConfigurationTemplatesOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Launch/DescribeLaunchConfigurationTemplatesOperationRequest.cs` |
| `DescribeLaunchConfigurationTemplatesRequest` | `src/AmazonApplicationMigrationService/Models/DescribeLaunchConfigurationTemplatesRequest.cs` |
| `DescribeLaunchConfigurationTemplatesResponse` | `src/AmazonApplicationMigrationService/Models/DescribeLaunchConfigurationTemplatesResponse.cs` |
| `DescribeLaunchConfigurationTemplatesError` | `src/AmazonApplicationMigrationService/Errors/DescribeLaunchConfigurationTemplatesError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### GetLaunchConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetLaunchConfiguration(GetLaunchConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `LaunchConfiguration`
- **Result**: `Task<ApiResult<LaunchConfiguration, GetLaunchConfigurationError>> GetLaunchConfigurationAsResult(GetLaunchConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLaunchConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLaunchConfigurationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Launch/GetLaunchConfigurationOperationRequest.cs` |
| `GetLaunchConfigurationRequest` | `src/AmazonApplicationMigrationService/Models/GetLaunchConfigurationRequest.cs` |
| `LaunchConfiguration` | `src/AmazonApplicationMigrationService/Models/LaunchConfiguration.cs` |
| `GetLaunchConfigurationError` | `src/AmazonApplicationMigrationService/Errors/GetLaunchConfigurationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### UpdateLaunchConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLaunchConfiguration(UpdateLaunchConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `LaunchConfiguration`
- **Result**: `Task<ApiResult<LaunchConfiguration, UpdateLaunchConfigurationError>> UpdateLaunchConfigurationAsResult(UpdateLaunchConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLaunchConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLaunchConfigurationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Launch/UpdateLaunchConfigurationOperationRequest.cs` |
| `UpdateLaunchConfigurationRequest` | `src/AmazonApplicationMigrationService/Models/UpdateLaunchConfigurationRequest.cs` |
| `LaunchConfiguration` | `src/AmazonApplicationMigrationService/Models/LaunchConfiguration.cs` |
| `UpdateLaunchConfigurationError` | `src/AmazonApplicationMigrationService/Errors/UpdateLaunchConfigurationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### UpdateLaunchConfigurationTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLaunchConfigurationTemplate(UpdateLaunchConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `LaunchConfigurationTemplate`
- **Result**: `Task<ApiResult<LaunchConfigurationTemplate, UpdateLaunchConfigurationTemplateError>> UpdateLaunchConfigurationTemplateAsResult(UpdateLaunchConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLaunchConfigurationTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLaunchConfigurationTemplateOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Launch/UpdateLaunchConfigurationTemplateOperationRequest.cs` |
| `UpdateLaunchConfigurationTemplateRequest` | `src/AmazonApplicationMigrationService/Models/UpdateLaunchConfigurationTemplateRequest.cs` |
| `LaunchConfigurationTemplate` | `src/AmazonApplicationMigrationService/Models/LaunchConfigurationTemplate.cs` |
| `UpdateLaunchConfigurationTemplateError` | `src/AmazonApplicationMigrationService/Errors/UpdateLaunchConfigurationTemplateError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

