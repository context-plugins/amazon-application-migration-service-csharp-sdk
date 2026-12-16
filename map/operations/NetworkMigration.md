<!-- Generated file — do not edit; regenerated with the SDK. -->

# NetworkMigration — operations

Accessor: `client.NetworkMigration` · Source: `src/AmazonApplicationMigrationService/Api/NetworkMigration.cs` · 25 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNetworkMigrationDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNetworkMigrationDefinition(CreateNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `NetworkMigrationDefinition`
- **Result**: `Task<ApiResult<NetworkMigrationDefinition, CreateNetworkMigrationDefinitionError>> CreateNetworkMigrationDefinitionAsResult(CreateNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateNetworkMigrationDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateNetworkMigrationDefinitionRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/CreateNetworkMigrationDefinitionRequest.cs` |
| `NetworkMigrationCreateNetworkMigrationDefinitionRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationCreateNetworkMigrationDefinitionRequest.cs` |
| `NetworkMigrationDefinition` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationDefinition.cs` |
| `CreateNetworkMigrationDefinitionError` | `src/AmazonApplicationMigrationService/Errors/CreateNetworkMigrationDefinitionError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |

### DeleteNetworkMigrationDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNetworkMigrationDefinition(DeleteNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteNetworkMigrationDefinitionError>> DeleteNetworkMigrationDefinitionAsResult(DeleteNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteNetworkMigrationDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteNetworkMigrationDefinitionRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/DeleteNetworkMigrationDefinitionRequest.cs` |
| `NetworkMigrationDeleteNetworkMigrationDefinitionRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationDeleteNetworkMigrationDefinitionRequest.cs` |
| `DeleteNetworkMigrationDefinitionError` | `src/AmazonApplicationMigrationService/Errors/DeleteNetworkMigrationDefinitionError.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### GetNetworkMigrationDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `GetNetworkMigrationDefinition(GetNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `NetworkMigrationDefinition`
- **Result**: `Task<ApiResult<NetworkMigrationDefinition, GetNetworkMigrationDefinitionError>> GetNetworkMigrationDefinitionAsResult(GetNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNetworkMigrationDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNetworkMigrationDefinitionRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/GetNetworkMigrationDefinitionRequest.cs` |
| `NetworkMigrationGetNetworkMigrationDefinitionRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationGetNetworkMigrationDefinitionRequest.cs` |
| `NetworkMigrationDefinition` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationDefinition.cs` |
| `GetNetworkMigrationDefinitionError` | `src/AmazonApplicationMigrationService/Errors/GetNetworkMigrationDefinitionError.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### GetNetworkMigrationMapperSegmentConstruct

- **Auth**: `options.Sigv4`
- **Signature**: `GetNetworkMigrationMapperSegmentConstruct(GetNetworkMigrationMapperSegmentConstructRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetNetworkMigrationMapperSegmentConstructResponse`
- **Result**: `Task<ApiResult<GetNetworkMigrationMapperSegmentConstructResponse, GetNetworkMigrationMapperSegmentConstructError>> GetNetworkMigrationMapperSegmentConstructAsResult(GetNetworkMigrationMapperSegmentConstructRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNetworkMigrationMapperSegmentConstructError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNetworkMigrationMapperSegmentConstructRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/GetNetworkMigrationMapperSegmentConstructRequest.cs` |
| `NetworkMigrationGetNetworkMigrationMapperSegmentConstructRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationGetNetworkMigrationMapperSegmentConstructRequest.cs` |
| `GetNetworkMigrationMapperSegmentConstructResponse` | `src/AmazonApplicationMigrationService/Models/GetNetworkMigrationMapperSegmentConstructResponse.cs` |
| `GetNetworkMigrationMapperSegmentConstructError` | `src/AmazonApplicationMigrationService/Errors/GetNetworkMigrationMapperSegmentConstructError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### ListImportFileEnrichments

- **Auth**: `options.Sigv4`
- **Signature**: `ListImportFileEnrichments(ListImportFileEnrichmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListImportFileEnrichmentsResponse`
- **Result**: `Task<ApiResult<ListImportFileEnrichmentsResponse, ListImportFileEnrichmentsError>> ListImportFileEnrichmentsAsResult(ListImportFileEnrichmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListImportFileEnrichmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListImportFileEnrichmentsRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListImportFileEnrichmentsRequest.cs` |
| `NetworkMigrationListImportFileEnrichmentsRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListImportFileEnrichmentsRequest.cs` |
| `ListImportFileEnrichmentsResponse` | `src/AmazonApplicationMigrationService/Models/ListImportFileEnrichmentsResponse.cs` |
| `ListImportFileEnrichmentsError` | `src/AmazonApplicationMigrationService/Errors/ListImportFileEnrichmentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |

### ListNetworkMigrationAnalyses

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationAnalyses(ListNetworkMigrationAnalysesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationAnalysesResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationAnalysesResponse, ListNetworkMigrationAnalysesError>> ListNetworkMigrationAnalysesAsResult(ListNetworkMigrationAnalysesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationAnalysesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationAnalysesRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationAnalysesRequest.cs` |
| `NetworkMigrationListNetworkMigrationAnalysesRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationAnalysesRequest.cs` |
| `ListNetworkMigrationAnalysesResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationAnalysesResponse.cs` |
| `ListNetworkMigrationAnalysesError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationAnalysesError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### ListNetworkMigrationAnalysisResults

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationAnalysisResults(ListNetworkMigrationAnalysisResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationAnalysisResultsResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationAnalysisResultsResponse, ListNetworkMigrationAnalysisResultsError>> ListNetworkMigrationAnalysisResultsAsResult(ListNetworkMigrationAnalysisResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationAnalysisResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationAnalysisResultsRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationAnalysisResultsRequest.cs` |
| `NetworkMigrationListNetworkMigrationAnalysisResultsRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationAnalysisResultsRequest.cs` |
| `ListNetworkMigrationAnalysisResultsResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationAnalysisResultsResponse.cs` |
| `ListNetworkMigrationAnalysisResultsError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationAnalysisResultsError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### ListNetworkMigrationCodeGenerationSegments

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationCodeGenerationSegments(ListNetworkMigrationCodeGenerationSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationCodeGenerationSegmentsResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationCodeGenerationSegmentsResponse, ListNetworkMigrationCodeGenerationSegmentsError>> ListNetworkMigrationCodeGenerationSegmentsAsResult(ListNetworkMigrationCodeGenerationSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationCodeGenerationSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationCodeGenerationSegmentsRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationCodeGenerationSegmentsRequest.cs` |
| `NetworkMigrationListNetworkMigrationCodeGenerationSegmentsRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationCodeGenerationSegmentsRequest.cs` |
| `ListNetworkMigrationCodeGenerationSegmentsResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationCodeGenerationSegmentsResponse.cs` |
| `ListNetworkMigrationCodeGenerationSegmentsError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationCodeGenerationSegmentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### ListNetworkMigrationCodeGenerations

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationCodeGenerations(ListNetworkMigrationCodeGenerationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationCodeGenerationsResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationCodeGenerationsResponse, ListNetworkMigrationCodeGenerationsError>> ListNetworkMigrationCodeGenerationsAsResult(ListNetworkMigrationCodeGenerationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationCodeGenerationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationCodeGenerationsRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationCodeGenerationsRequest.cs` |
| `NetworkMigrationListNetworkMigrationCodeGenerationsRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationCodeGenerationsRequest.cs` |
| `ListNetworkMigrationCodeGenerationsResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationCodeGenerationsResponse.cs` |
| `ListNetworkMigrationCodeGenerationsError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationCodeGenerationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### ListNetworkMigrationDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationDefinitions(ListNetworkMigrationDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationDefinitionsResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationDefinitionsResponse, ListNetworkMigrationDefinitionsError>> ListNetworkMigrationDefinitionsAsResult(ListNetworkMigrationDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationDefinitionsRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationDefinitionsRequest.cs` |
| `NetworkMigrationListNetworkMigrationDefinitionsRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationDefinitionsRequest.cs` |
| `ListNetworkMigrationDefinitionsResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationDefinitionsResponse.cs` |
| `ListNetworkMigrationDefinitionsError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationDefinitionsError.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |

### ListNetworkMigrationDeployedStacks

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationDeployedStacks(ListNetworkMigrationDeployedStacksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationDeployedStacksResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationDeployedStacksResponse, ListNetworkMigrationDeployedStacksError>> ListNetworkMigrationDeployedStacksAsResult(ListNetworkMigrationDeployedStacksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationDeployedStacksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationDeployedStacksRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationDeployedStacksRequest.cs` |
| `NetworkMigrationListNetworkMigrationDeployedStacksRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationDeployedStacksRequest.cs` |
| `ListNetworkMigrationDeployedStacksResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationDeployedStacksResponse.cs` |
| `ListNetworkMigrationDeployedStacksError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationDeployedStacksError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### ListNetworkMigrationDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationDeployments(ListNetworkMigrationDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationDeployerJobResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationDeployerJobResponse, ListNetworkMigrationDeploymentsError>> ListNetworkMigrationDeploymentsAsResult(ListNetworkMigrationDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationDeploymentsRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationDeploymentsRequest.cs` |
| `NetworkMigrationListNetworkMigrationDeploymentsRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationDeploymentsRequest.cs` |
| `ListNetworkMigrationDeployerJobResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationDeployerJobResponse.cs` |
| `ListNetworkMigrationDeploymentsError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationDeploymentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### ListNetworkMigrationExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationExecutions(ListNetworkMigrationExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationExecutionsResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationExecutionsResponse, ListNetworkMigrationExecutionsError>> ListNetworkMigrationExecutionsAsResult(ListNetworkMigrationExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationExecutionsRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationExecutionsRequest.cs` |
| `NetworkMigrationListNetworkMigrationExecutionsRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationExecutionsRequest.cs` |
| `ListNetworkMigrationExecutionsResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationExecutionsResponse.cs` |
| `ListNetworkMigrationExecutionsError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationExecutionsError.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### ListNetworkMigrationMapperSegmentConstructs

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationMapperSegmentConstructs(ListNetworkMigrationMapperSegmentConstructsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationMapperSegmentConstructsResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationMapperSegmentConstructsResponse, ListNetworkMigrationMapperSegmentConstructsError>> ListNetworkMigrationMapperSegmentConstructsAsResult(ListNetworkMigrationMapperSegmentConstructsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationMapperSegmentConstructsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationMapperSegmentConstructsRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationMapperSegmentConstructsRequest.cs` |
| `NetworkMigrationListNetworkMigrationMapperSegmentConstructsRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationMapperSegmentConstructsRequest.cs` |
| `ListNetworkMigrationMapperSegmentConstructsResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationMapperSegmentConstructsResponse.cs` |
| `ListNetworkMigrationMapperSegmentConstructsError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationMapperSegmentConstructsError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### ListNetworkMigrationMapperSegments

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationMapperSegments(ListNetworkMigrationMapperSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationMapperSegmentsResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationMapperSegmentsResponse, ListNetworkMigrationMapperSegmentsError>> ListNetworkMigrationMapperSegmentsAsResult(ListNetworkMigrationMapperSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationMapperSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationMapperSegmentsRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationMapperSegmentsRequest.cs` |
| `NetworkMigrationListNetworkMigrationMapperSegmentsRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationMapperSegmentsRequest.cs` |
| `ListNetworkMigrationMapperSegmentsResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationMapperSegmentsResponse.cs` |
| `ListNetworkMigrationMapperSegmentsError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationMapperSegmentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### ListNetworkMigrationMappingUpdates

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationMappingUpdates(ListNetworkMigrationMappingUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationMappingUpdatesResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationMappingUpdatesResponse, ListNetworkMigrationMappingUpdatesError>> ListNetworkMigrationMappingUpdatesAsResult(ListNetworkMigrationMappingUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationMappingUpdatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationMappingUpdatesRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationMappingUpdatesRequest.cs` |
| `NetworkMigrationListNetworkMigrationMappingUpdatesRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationMappingUpdatesRequest.cs` |
| `ListNetworkMigrationMappingUpdatesResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationMappingUpdatesResponse.cs` |
| `ListNetworkMigrationMappingUpdatesError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationMappingUpdatesError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### ListNetworkMigrationMappings

- **Auth**: `options.Sigv4`
- **Signature**: `ListNetworkMigrationMappings(ListNetworkMigrationMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListNetworkMigrationMappingsResponse`
- **Result**: `Task<ApiResult<ListNetworkMigrationMappingsResponse, ListNetworkMigrationMappingsError>> ListNetworkMigrationMappingsAsResult(ListNetworkMigrationMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNetworkMigrationMappingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNetworkMigrationMappingsRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationMappingsRequest.cs` |
| `NetworkMigrationListNetworkMigrationMappingsRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationListNetworkMigrationMappingsRequest.cs` |
| `ListNetworkMigrationMappingsResponse` | `src/AmazonApplicationMigrationService/Models/ListNetworkMigrationMappingsResponse.cs` |
| `ListNetworkMigrationMappingsError` | `src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationMappingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### StartImportFileEnrichment

- **Auth**: `options.Sigv4`
- **Signature**: `StartImportFileEnrichment(StartImportFileEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartImportFileEnrichmentResponse`
- **Result**: `Task<ApiResult<StartImportFileEnrichmentResponse, StartImportFileEnrichmentError>> StartImportFileEnrichmentAsResult(StartImportFileEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartImportFileEnrichmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartImportFileEnrichmentRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartImportFileEnrichmentRequest.cs` |
| `NetworkMigrationStartImportFileEnrichmentRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationStartImportFileEnrichmentRequest.cs` |
| `StartImportFileEnrichmentResponse` | `src/AmazonApplicationMigrationService/Models/StartImportFileEnrichmentResponse.cs` |
| `StartImportFileEnrichmentError` | `src/AmazonApplicationMigrationService/Errors/StartImportFileEnrichmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### StartNetworkMigrationAnalysis

- **Auth**: `options.Sigv4`
- **Signature**: `StartNetworkMigrationAnalysis(StartNetworkMigrationAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartNetworkMigrationAnalysisResponse`
- **Result**: `Task<ApiResult<StartNetworkMigrationAnalysisResponse, StartNetworkMigrationAnalysisError>> StartNetworkMigrationAnalysisAsResult(StartNetworkMigrationAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartNetworkMigrationAnalysisError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNetworkMigrationAnalysisRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartNetworkMigrationAnalysisRequest.cs` |
| `NetworkMigrationStartNetworkMigrationAnalysisRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationStartNetworkMigrationAnalysisRequest.cs` |
| `StartNetworkMigrationAnalysisResponse` | `src/AmazonApplicationMigrationService/Models/StartNetworkMigrationAnalysisResponse.cs` |
| `StartNetworkMigrationAnalysisError` | `src/AmazonApplicationMigrationService/Errors/StartNetworkMigrationAnalysisError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### StartNetworkMigrationCodeGeneration

- **Auth**: `options.Sigv4`
- **Signature**: `StartNetworkMigrationCodeGeneration(StartNetworkMigrationCodeGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartNetworkMigrationCodeGenerationResponse`
- **Result**: `Task<ApiResult<StartNetworkMigrationCodeGenerationResponse, StartNetworkMigrationCodeGenerationError>> StartNetworkMigrationCodeGenerationAsResult(StartNetworkMigrationCodeGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartNetworkMigrationCodeGenerationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNetworkMigrationCodeGenerationRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartNetworkMigrationCodeGenerationRequest.cs` |
| `NetworkMigrationStartNetworkMigrationCodeGenerationRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationStartNetworkMigrationCodeGenerationRequest.cs` |
| `StartNetworkMigrationCodeGenerationResponse` | `src/AmazonApplicationMigrationService/Models/StartNetworkMigrationCodeGenerationResponse.cs` |
| `StartNetworkMigrationCodeGenerationError` | `src/AmazonApplicationMigrationService/Errors/StartNetworkMigrationCodeGenerationError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### StartNetworkMigrationDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `StartNetworkMigrationDeployment(StartNetworkMigrationDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartNetworkMigrationDeployerJobResponse`
- **Result**: `Task<ApiResult<StartNetworkMigrationDeployerJobResponse, StartNetworkMigrationDeploymentError>> StartNetworkMigrationDeploymentAsResult(StartNetworkMigrationDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartNetworkMigrationDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNetworkMigrationDeploymentRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartNetworkMigrationDeploymentRequest.cs` |
| `NetworkMigrationStartNetworkMigrationDeploymentRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationStartNetworkMigrationDeploymentRequest.cs` |
| `StartNetworkMigrationDeployerJobResponse` | `src/AmazonApplicationMigrationService/Models/StartNetworkMigrationDeployerJobResponse.cs` |
| `StartNetworkMigrationDeploymentError` | `src/AmazonApplicationMigrationService/Errors/StartNetworkMigrationDeploymentError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### StartNetworkMigrationMapping

- **Auth**: `options.Sigv4`
- **Signature**: `StartNetworkMigrationMapping(StartNetworkMigrationMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartNetworkMigrationMappingResponse`
- **Result**: `Task<ApiResult<StartNetworkMigrationMappingResponse, StartNetworkMigrationMappingError>> StartNetworkMigrationMappingAsResult(StartNetworkMigrationMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartNetworkMigrationMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNetworkMigrationMappingRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartNetworkMigrationMappingRequest.cs` |
| `NetworkMigrationStartNetworkMigrationMappingRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationStartNetworkMigrationMappingRequest.cs` |
| `StartNetworkMigrationMappingResponse` | `src/AmazonApplicationMigrationService/Models/StartNetworkMigrationMappingResponse.cs` |
| `StartNetworkMigrationMappingError` | `src/AmazonApplicationMigrationService/Errors/StartNetworkMigrationMappingError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### StartNetworkMigrationMappingUpdate

- **Auth**: `options.Sigv4`
- **Signature**: `StartNetworkMigrationMappingUpdate(StartNetworkMigrationMappingUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartNetworkMigrationMappingUpdateResponse`
- **Result**: `Task<ApiResult<StartNetworkMigrationMappingUpdateResponse, StartNetworkMigrationMappingUpdateError>> StartNetworkMigrationMappingUpdateAsResult(StartNetworkMigrationMappingUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartNetworkMigrationMappingUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNetworkMigrationMappingUpdateRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartNetworkMigrationMappingUpdateRequest.cs` |
| `NetworkMigrationStartNetworkMigrationMappingUpdateRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationStartNetworkMigrationMappingUpdateRequest.cs` |
| `StartNetworkMigrationMappingUpdateResponse` | `src/AmazonApplicationMigrationService/Models/StartNetworkMigrationMappingUpdateResponse.cs` |
| `StartNetworkMigrationMappingUpdateError` | `src/AmazonApplicationMigrationService/Errors/StartNetworkMigrationMappingUpdateError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonApplicationMigrationService/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonApplicationMigrationService/Models/ThrottlingException.cs` |

### UpdateNetworkMigrationDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNetworkMigrationDefinition(UpdateNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `NetworkMigrationDefinition`
- **Result**: `Task<ApiResult<NetworkMigrationDefinition, UpdateNetworkMigrationDefinitionError>> UpdateNetworkMigrationDefinitionAsResult(UpdateNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateNetworkMigrationDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNetworkMigrationDefinitionRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/UpdateNetworkMigrationDefinitionRequest.cs` |
| `NetworkMigrationUpdateNetworkMigrationDefinitionRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationUpdateNetworkMigrationDefinitionRequest.cs` |
| `NetworkMigrationDefinition` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationDefinition.cs` |
| `UpdateNetworkMigrationDefinitionError` | `src/AmazonApplicationMigrationService/Errors/UpdateNetworkMigrationDefinitionError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

### UpdateNetworkMigrationMapperSegment

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNetworkMigrationMapperSegment(UpdateNetworkMigrationMapperSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `NetworkMigrationMapperSegment`
- **Result**: `Task<ApiResult<NetworkMigrationMapperSegment, UpdateNetworkMigrationMapperSegmentError>> UpdateNetworkMigrationMapperSegmentAsResult(UpdateNetworkMigrationMapperSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateNetworkMigrationMapperSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNetworkMigrationMapperSegmentRequest` | `src/AmazonApplicationMigrationService/Requests/NetworkMigration/UpdateNetworkMigrationMapperSegmentRequest.cs` |
| `NetworkMigrationUpdateNetworkMigrationMapperSegmentRequest` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationUpdateNetworkMigrationMapperSegmentRequest.cs` |
| `NetworkMigrationMapperSegment` | `src/AmazonApplicationMigrationService/Models/NetworkMigrationMapperSegment.cs` |
| `UpdateNetworkMigrationMapperSegmentError` | `src/AmazonApplicationMigrationService/Errors/UpdateNetworkMigrationMapperSegmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonApplicationMigrationService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonApplicationMigrationService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |

