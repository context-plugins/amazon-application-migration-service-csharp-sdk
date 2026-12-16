<!-- Generated file — do not edit; regenerated with the SDK. -->

# Waves — operations

Accessor: `client.Waves` · Source: `src/AmazonApplicationMigrationService/Api/Waves.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateApplications

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateApplications(AssociateApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateApplicationsError>> AssociateApplicationsAsResult(AssociateApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateApplicationsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Waves/AssociateApplicationsOperationRequest.cs` |
| `AssociateApplicationsRequest` | `src/AmazonApplicationMigrationService/Models/AssociateApplicationsRequest.cs` |
| `AssociateApplicationsError` | `src/AmazonApplicationMigrationService/Errors/AssociateApplicationsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### CreateWave

- **Auth**: `options.Sigv4`
- **Signature**: `CreateWave(CreateWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Wave`
- **Result**: `Task<ApiResult<Wave, CreateWaveError>> CreateWaveAsResult(CreateWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWaveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWaveOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Waves/CreateWaveOperationRequest.cs` |
| `CreateWaveRequest` | `src/AmazonApplicationMigrationService/Models/CreateWaveRequest.cs` |
| `Wave` | `src/AmazonApplicationMigrationService/Models/Wave.cs` |
| `CreateWaveError` | `src/AmazonApplicationMigrationService/Errors/CreateWaveError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### DeleteWave

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWave(DeleteWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWaveError>> DeleteWaveAsResult(DeleteWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWaveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWaveOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Waves/DeleteWaveOperationRequest.cs` |
| `DeleteWaveRequest` | `src/AmazonApplicationMigrationService/Models/DeleteWaveRequest.cs` |
| `DeleteWaveError` | `src/AmazonApplicationMigrationService/Errors/DeleteWaveError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### ListWaves

- **Auth**: `options.Sigv4`
- **Signature**: `ListWaves(ListWavesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListWavesResponse`
- **Result**: `Task<ApiResult<ListWavesResponse, ListWavesError>> ListWavesAsResult(ListWavesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWavesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWavesOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Waves/ListWavesOperationRequest.cs` |
| `ListWavesRequest` | `src/AmazonApplicationMigrationService/Models/ListWavesRequest.cs` |
| `ListWavesResponse` | `src/AmazonApplicationMigrationService/Models/ListWavesResponse.cs` |
| `ListWavesError` | `src/AmazonApplicationMigrationService/Errors/ListWavesError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### UpdateWave

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWave(UpdateWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Wave`
- **Result**: `Task<ApiResult<Wave, UpdateWaveError>> UpdateWaveAsResult(UpdateWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWaveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWaveOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Waves/UpdateWaveOperationRequest.cs` |
| `UpdateWaveRequest` | `src/AmazonApplicationMigrationService/Models/UpdateWaveRequest.cs` |
| `Wave` | `src/AmazonApplicationMigrationService/Models/Wave.cs` |
| `UpdateWaveError` | `src/AmazonApplicationMigrationService/Errors/UpdateWaveError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

