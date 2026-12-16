<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonApplicationMigrationService/Api/Operations.cs` · 26 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ArchiveWave

- **Auth**: `options.Sigv4`
- **Signature**: `ArchiveWave(ArchiveWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Wave`
- **Result**: `Task<ApiResult<Wave, ArchiveWaveError>> ArchiveWaveAsResult(ArchiveWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ArchiveWaveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArchiveWaveOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/ArchiveWaveOperationRequest.cs` |
| `ArchiveWaveRequest` | `src/AmazonApplicationMigrationService/Models/ArchiveWaveRequest.cs` |
| `Wave` | `src/AmazonApplicationMigrationService/Models/Wave.cs` |
| `ArchiveWaveError` | `src/AmazonApplicationMigrationService/Errors/ArchiveWaveError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### ChangeServerLifeCycleState

- **Auth**: `options.Sigv4`
- **Signature**: `ChangeServerLifeCycleState(ChangeServerLifeCycleStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, ChangeServerLifeCycleStateError>> ChangeServerLifeCycleStateAsResult(ChangeServerLifeCycleStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ChangeServerLifeCycleStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ChangeServerLifeCycleStateOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/ChangeServerLifeCycleStateOperationRequest.cs` |
| `ChangeServerLifeCycleStateRequest` | `src/AmazonApplicationMigrationService/Models/ChangeServerLifeCycleStateRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `ChangeServerLifeCycleStateError` | `src/AmazonApplicationMigrationService/Errors/ChangeServerLifeCycleStateError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### CreateConnector

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnector(CreateConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Connector`
- **Result**: `Task<ApiResult<Connector, CreateConnectorError>> CreateConnectorAsResult(CreateConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectorOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/CreateConnectorOperationRequest.cs` |
| `CreateConnectorRequest` | `src/AmazonApplicationMigrationService/Models/CreateConnectorRequest.cs` |
| `Connector` | `src/AmazonApplicationMigrationService/Models/Connector.cs` |
| `CreateConnectorError` | `src/AmazonApplicationMigrationService/Errors/CreateConnectorError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### DeleteConnector

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnector(DeleteConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteConnectorError>> DeleteConnectorAsResult(DeleteConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectorOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/DeleteConnectorOperationRequest.cs` |
| `DeleteConnectorRequest` | `src/AmazonApplicationMigrationService/Models/DeleteConnectorRequest.cs` |
| `DeleteConnectorError` | `src/AmazonApplicationMigrationService/Errors/DeleteConnectorError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### DeleteJob

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteJob(DeleteJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteJobError>> DeleteJobAsResult(DeleteJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteJobOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/DeleteJobOperationRequest.cs` |
| `DeleteJobRequest` | `src/AmazonApplicationMigrationService/Models/DeleteJobRequest.cs` |
| `DeleteJobError` | `src/AmazonApplicationMigrationService/Errors/DeleteJobError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### DeleteVcenterClient

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVcenterClient(DeleteVcenterClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteVcenterClientError>> DeleteVcenterClientAsResult(DeleteVcenterClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteVcenterClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVcenterClientOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/DeleteVcenterClientOperationRequest.cs` |
| `DeleteVcenterClientRequest` | `src/AmazonApplicationMigrationService/Models/DeleteVcenterClientRequest.cs` |
| `DeleteVcenterClientError` | `src/AmazonApplicationMigrationService/Errors/DeleteVcenterClientError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### DisassociateApplications

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateApplications(DisassociateApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateApplicationsError>> DisassociateApplicationsAsResult(DisassociateApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateApplicationsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/DisassociateApplicationsOperationRequest.cs` |
| `DisassociateApplicationsRequest` | `src/AmazonApplicationMigrationService/Models/DisassociateApplicationsRequest.cs` |
| `DisassociateApplicationsError` | `src/AmazonApplicationMigrationService/Errors/DisassociateApplicationsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### ListConnectors

- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectors(ListConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListConnectorsResponse`
- **Result**: `Task<ApiResult<ListConnectorsResponse, ListConnectorsError>> ListConnectorsAsResult(ListConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectorsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/ListConnectorsOperationRequest.cs` |
| `ListConnectorsRequest` | `src/AmazonApplicationMigrationService/Models/ListConnectorsRequest.cs` |
| `ListConnectorsResponse` | `src/AmazonApplicationMigrationService/Models/ListConnectorsResponse.cs` |
| `ListConnectorsError` | `src/AmazonApplicationMigrationService/Errors/ListConnectorsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### ListExports

- **Auth**: `options.Sigv4`
- **Signature**: `ListExports(ListExportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListExportsResponse`
- **Result**: `Task<ApiResult<ListExportsResponse, ListExportsError>> ListExportsAsResult(ListExportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListExportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExportsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/ListExportsOperationRequest.cs` |
| `ListExportsRequest` | `src/AmazonApplicationMigrationService/Models/ListExportsRequest.cs` |
| `ListExportsResponse` | `src/AmazonApplicationMigrationService/Models/ListExportsResponse.cs` |
| `ListExportsError` | `src/AmazonApplicationMigrationService/Errors/ListExportsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### ListImportErrors

- **Auth**: `options.Sigv4`
- **Signature**: `ListImportErrors(ListImportErrorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListImportErrorsResponse`
- **Result**: `Task<ApiResult<ListImportErrorsResponse, ListImportErrorsError>> ListImportErrorsAsResult(ListImportErrorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListImportErrorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListImportErrorsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/ListImportErrorsOperationRequest.cs` |
| `ListImportErrorsRequest` | `src/AmazonApplicationMigrationService/Models/ListImportErrorsRequest.cs` |
| `ListImportErrorsResponse` | `src/AmazonApplicationMigrationService/Models/ListImportErrorsResponse.cs` |
| `ListImportErrorsError` | `src/AmazonApplicationMigrationService/Errors/ListImportErrorsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### ListImports

- **Auth**: `options.Sigv4`
- **Signature**: `ListImports(ListImportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListImportsResponse`
- **Result**: `Task<ApiResult<ListImportsResponse, ListImportsError>> ListImportsAsResult(ListImportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListImportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListImportsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/ListImportsOperationRequest.cs` |
| `ListImportsRequest` | `src/AmazonApplicationMigrationService/Models/ListImportsRequest.cs` |
| `ListImportsResponse` | `src/AmazonApplicationMigrationService/Models/ListImportsResponse.cs` |
| `ListImportsError` | `src/AmazonApplicationMigrationService/Errors/ListImportsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### ListManagedAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `ListManagedAccounts(ListManagedAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListManagedAccountsResponse`
- **Result**: `Task<ApiResult<ListManagedAccountsResponse, ListManagedAccountsError>> ListManagedAccountsAsResult(ListManagedAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListManagedAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListManagedAccountsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/ListManagedAccountsOperationRequest.cs` |
| `ListManagedAccountsRequest` | `src/AmazonApplicationMigrationService/Models/ListManagedAccountsRequest.cs` |
| `ListManagedAccountsResponse` | `src/AmazonApplicationMigrationService/Models/ListManagedAccountsResponse.cs` |
| `ListManagedAccountsError` | `src/AmazonApplicationMigrationService/Errors/ListManagedAccountsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### PauseReplication

- **Auth**: `options.Sigv4`
- **Signature**: `PauseReplication(PauseReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, PauseReplicationError>> PauseReplicationAsResult(PauseReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PauseReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PauseReplicationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/PauseReplicationOperationRequest.cs` |
| `PauseReplicationRequest` | `src/AmazonApplicationMigrationService/Models/PauseReplicationRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `PauseReplicationError` | `src/AmazonApplicationMigrationService/Errors/PauseReplicationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### PutSourceServerAction

- **Auth**: `options.Sigv4`
- **Signature**: `PutSourceServerAction(PutSourceServerActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServerActionDocument`
- **Result**: `Task<ApiResult<SourceServerActionDocument, PutSourceServerActionError>> PutSourceServerActionAsResult(PutSourceServerActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutSourceServerActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutSourceServerActionOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/PutSourceServerActionOperationRequest.cs` |
| `PutSourceServerActionRequest` | `src/AmazonApplicationMigrationService/Models/PutSourceServerActionRequest.cs` |
| `SourceServerActionDocument` | `src/AmazonApplicationMigrationService/Models/SourceServerActionDocument.cs` |
| `PutSourceServerActionError` | `src/AmazonApplicationMigrationService/Errors/PutSourceServerActionError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### PutTemplateAction

- **Auth**: `options.Sigv4`
- **Signature**: `PutTemplateAction(PutTemplateActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TemplateActionDocument`
- **Result**: `Task<ApiResult<TemplateActionDocument, PutTemplateActionError>> PutTemplateActionAsResult(PutTemplateActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutTemplateActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutTemplateActionOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/PutTemplateActionOperationRequest.cs` |
| `PutTemplateActionRequest` | `src/AmazonApplicationMigrationService/Models/PutTemplateActionRequest.cs` |
| `TemplateActionDocument` | `src/AmazonApplicationMigrationService/Models/TemplateActionDocument.cs` |
| `PutTemplateActionError` | `src/AmazonApplicationMigrationService/Errors/PutTemplateActionError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### RemoveSourceServerAction

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveSourceServerAction(RemoveSourceServerActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RemoveSourceServerActionError>> RemoveSourceServerActionAsResult(RemoveSourceServerActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveSourceServerActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveSourceServerActionOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/RemoveSourceServerActionOperationRequest.cs` |
| `RemoveSourceServerActionRequest` | `src/AmazonApplicationMigrationService/Models/RemoveSourceServerActionRequest.cs` |
| `RemoveSourceServerActionError` | `src/AmazonApplicationMigrationService/Errors/RemoveSourceServerActionError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### RemoveTemplateAction

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTemplateAction(RemoveTemplateActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RemoveTemplateActionError>> RemoveTemplateActionAsResult(RemoveTemplateActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTemplateActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTemplateActionOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/RemoveTemplateActionOperationRequest.cs` |
| `RemoveTemplateActionRequest` | `src/AmazonApplicationMigrationService/Models/RemoveTemplateActionRequest.cs` |
| `RemoveTemplateActionError` | `src/AmazonApplicationMigrationService/Errors/RemoveTemplateActionError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### ResumeReplication

- **Auth**: `options.Sigv4`
- **Signature**: `ResumeReplication(ResumeReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, ResumeReplicationError>> ResumeReplicationAsResult(ResumeReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResumeReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResumeReplicationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/ResumeReplicationOperationRequest.cs` |
| `ResumeReplicationRequest` | `src/AmazonApplicationMigrationService/Models/ResumeReplicationRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `ResumeReplicationError` | `src/AmazonApplicationMigrationService/Errors/ResumeReplicationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### StartExport

- **Auth**: `options.Sigv4`
- **Signature**: `StartExport(StartExportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartExportResponse`
- **Result**: `Task<ApiResult<StartExportResponse, StartExportError>> StartExportAsResult(StartExportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartExportOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/StartExportOperationRequest.cs` |
| `StartExportRequest` | `src/AmazonApplicationMigrationService/Models/StartExportRequest.cs` |
| `StartExportResponse` | `src/AmazonApplicationMigrationService/Models/StartExportResponse.cs` |
| `StartExportError` | `src/AmazonApplicationMigrationService/Errors/StartExportError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |

### StartImport

- **Auth**: `options.Sigv4`
- **Signature**: `StartImport(StartImportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartImportResponse`
- **Result**: `Task<ApiResult<StartImportResponse, StartImportError>> StartImportAsResult(StartImportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartImportError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartImportOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/StartImportOperationRequest.cs` |
| `StartImportRequest` | `src/AmazonApplicationMigrationService/Models/StartImportRequest.cs` |
| `StartImportResponse` | `src/AmazonApplicationMigrationService/Models/StartImportResponse.cs` |
| `StartImportError` | `src/AmazonApplicationMigrationService/Errors/StartImportError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### StartReplication

- **Auth**: `options.Sigv4`
- **Signature**: `StartReplication(StartReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, StartReplicationError>> StartReplicationAsResult(StartReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReplicationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/StartReplicationOperationRequest.cs` |
| `StartReplicationRequest` | `src/AmazonApplicationMigrationService/Models/StartReplicationRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `StartReplicationError` | `src/AmazonApplicationMigrationService/Errors/StartReplicationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### StopReplication

- **Auth**: `options.Sigv4`
- **Signature**: `StopReplication(StopReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, StopReplicationError>> StopReplicationAsResult(StopReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopReplicationOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/StopReplicationOperationRequest.cs` |
| `StopReplicationRequest` | `src/AmazonApplicationMigrationService/Models/StopReplicationRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `StopReplicationError` | `src/AmazonApplicationMigrationService/Errors/StopReplicationError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### UnarchiveWave

- **Auth**: `options.Sigv4`
- **Signature**: `UnarchiveWave(UnarchiveWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Wave`
- **Result**: `Task<ApiResult<Wave, UnarchiveWaveError>> UnarchiveWaveAsResult(UnarchiveWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnarchiveWaveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnarchiveWaveOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/UnarchiveWaveOperationRequest.cs` |
| `UnarchiveWaveRequest` | `src/AmazonApplicationMigrationService/Models/UnarchiveWaveRequest.cs` |
| `Wave` | `src/AmazonApplicationMigrationService/Models/Wave.cs` |
| `UnarchiveWaveError` | `src/AmazonApplicationMigrationService/Errors/UnarchiveWaveError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### UpdateConnector

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnector(UpdateConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Connector`
- **Result**: `Task<ApiResult<Connector, UpdateConnectorError>> UpdateConnectorAsResult(UpdateConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectorOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/UpdateConnectorOperationRequest.cs` |
| `UpdateConnectorRequest` | `src/AmazonApplicationMigrationService/Models/UpdateConnectorRequest.cs` |
| `Connector` | `src/AmazonApplicationMigrationService/Models/Connector.cs` |
| `UpdateConnectorError` | `src/AmazonApplicationMigrationService/Errors/UpdateConnectorError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### UpdateSourceServer

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSourceServer(UpdateSourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, UpdateSourceServerError>> UpdateSourceServerAsResult(UpdateSourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSourceServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSourceServerOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/UpdateSourceServerOperationRequest.cs` |
| `UpdateSourceServerRequest` | `src/AmazonApplicationMigrationService/Models/UpdateSourceServerRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `UpdateSourceServerError` | `src/AmazonApplicationMigrationService/Errors/UpdateSourceServerError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### UpdateSourceServerReplicationType

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSourceServerReplicationType(UpdateSourceServerReplicationTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, UpdateSourceServerReplicationTypeError>> UpdateSourceServerReplicationTypeAsResult(UpdateSourceServerReplicationTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSourceServerReplicationTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSourceServerReplicationTypeOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Operations/UpdateSourceServerReplicationTypeOperationRequest.cs` |
| `UpdateSourceServerReplicationTypeRequest` | `src/AmazonApplicationMigrationService/Models/UpdateSourceServerReplicationTypeRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `UpdateSourceServerReplicationTypeError` | `src/AmazonApplicationMigrationService/Errors/UpdateSourceServerReplicationTypeError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

