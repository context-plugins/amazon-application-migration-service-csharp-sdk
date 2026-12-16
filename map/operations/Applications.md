<!-- Generated file — do not edit; regenerated with the SDK. -->

# Applications — operations

Accessor: `client.Applications` · Source: `src/AmazonApplicationMigrationService/Api/Applications.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ArchiveApplication

- **Auth**: `options.Sigv4`
- **Signature**: `ArchiveApplication(ArchiveApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Application`
- **Result**: `Task<ApiResult<Application, ArchiveApplicationError>> ArchiveApplicationAsResult(ArchiveApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ArchiveApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArchiveApplicationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Applications/ArchiveApplicationOperationRequest.cs` |
| `ArchiveApplicationRequest` | `src/AmazonApplicationMigrationService/Models/ArchiveApplicationRequest.cs` |
| `Application` | `src/AmazonApplicationMigrationService/Models/Application.cs` |
| `ArchiveApplicationError` | `src/AmazonApplicationMigrationService/Errors/ArchiveApplicationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### AssociateSourceServers

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateSourceServers(AssociateSourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateSourceServersError>> AssociateSourceServersAsResult(AssociateSourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateSourceServersError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateSourceServersOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Applications/AssociateSourceServersOperationRequest.cs` |
| `AssociateSourceServersRequest` | `src/AmazonApplicationMigrationService/Models/AssociateSourceServersRequest.cs` |
| `AssociateSourceServersError` | `src/AmazonApplicationMigrationService/Errors/AssociateSourceServersError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### CreateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Application`
- **Result**: `Task<ApiResult<Application, CreateApplicationError>> CreateApplicationAsResult(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Applications/CreateApplicationOperationRequest.cs` |
| `CreateApplicationRequest` | `src/AmazonApplicationMigrationService/Models/CreateApplicationRequest.cs` |
| `Application` | `src/AmazonApplicationMigrationService/Models/Application.cs` |
| `CreateApplicationError` | `src/AmazonApplicationMigrationService/Errors/CreateApplicationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### DeleteApplication

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationError>> DeleteApplicationAsResult(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Applications/DeleteApplicationOperationRequest.cs` |
| `DeleteApplicationRequest` | `src/AmazonApplicationMigrationService/Models/DeleteApplicationRequest.cs` |
| `DeleteApplicationError` | `src/AmazonApplicationMigrationService/Errors/DeleteApplicationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### DisassociateSourceServers

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateSourceServers(DisassociateSourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateSourceServersError>> DisassociateSourceServersAsResult(DisassociateSourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateSourceServersError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateSourceServersOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Applications/DisassociateSourceServersOperationRequest.cs` |
| `DisassociateSourceServersRequest` | `src/AmazonApplicationMigrationService/Models/DisassociateSourceServersRequest.cs` |
| `DisassociateSourceServersError` | `src/AmazonApplicationMigrationService/Errors/DisassociateSourceServersError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### ListApplications

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListApplicationsResponse`
- **Result**: `Task<ApiResult<ListApplicationsResponse, ListApplicationsError>> ListApplicationsAsResult(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Applications/ListApplicationsOperationRequest.cs` |
| `ListApplicationsRequest` | `src/AmazonApplicationMigrationService/Models/ListApplicationsRequest.cs` |
| `ListApplicationsResponse` | `src/AmazonApplicationMigrationService/Models/ListApplicationsResponse.cs` |
| `ListApplicationsError` | `src/AmazonApplicationMigrationService/Errors/ListApplicationsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### UnarchiveApplication

- **Auth**: `options.Sigv4`
- **Signature**: `UnarchiveApplication(UnarchiveApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Application`
- **Result**: `Task<ApiResult<Application, UnarchiveApplicationError>> UnarchiveApplicationAsResult(UnarchiveApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnarchiveApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnarchiveApplicationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Applications/UnarchiveApplicationOperationRequest.cs` |
| `UnarchiveApplicationRequest` | `src/AmazonApplicationMigrationService/Models/UnarchiveApplicationRequest.cs` |
| `Application` | `src/AmazonApplicationMigrationService/Models/Application.cs` |
| `UnarchiveApplicationError` | `src/AmazonApplicationMigrationService/Errors/UnarchiveApplicationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### UpdateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Application`
- **Result**: `Task<ApiResult<Application, UpdateApplicationError>> UpdateApplicationAsResult(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Applications/UpdateApplicationOperationRequest.cs` |
| `UpdateApplicationRequest` | `src/AmazonApplicationMigrationService/Models/UpdateApplicationRequest.cs` |
| `Application` | `src/AmazonApplicationMigrationService/Models/Application.cs` |
| `UpdateApplicationError` | `src/AmazonApplicationMigrationService/Errors/UpdateApplicationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

