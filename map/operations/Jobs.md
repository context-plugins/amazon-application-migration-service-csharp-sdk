<!-- Generated file — do not edit; regenerated with the SDK. -->

# Jobs — operations

Accessor: `client.Jobs` · Source: `src/AmazonApplicationMigrationService/Api/Jobs.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeJobLogItems

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJobLogItems(DescribeJobLogItemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeJobLogItemsResponse`
- **Result**: `Task<ApiResult<DescribeJobLogItemsResponse, DescribeJobLogItemsError>> DescribeJobLogItemsAsResult(DescribeJobLogItemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobLogItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobLogItemsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Jobs/DescribeJobLogItemsOperationRequest.cs` |
| `DescribeJobLogItemsRequest` | `src/AmazonApplicationMigrationService/Models/DescribeJobLogItemsRequest.cs` |
| `DescribeJobLogItemsResponse` | `src/AmazonApplicationMigrationService/Models/DescribeJobLogItemsResponse.cs` |
| `DescribeJobLogItemsError` | `src/AmazonApplicationMigrationService/Errors/DescribeJobLogItemsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### DescribeJobs

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJobs(DescribeJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeJobsResponse`
- **Result**: `Task<ApiResult<DescribeJobsResponse, DescribeJobsError>> DescribeJobsAsResult(DescribeJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobsOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Jobs/DescribeJobsOperationRequest.cs` |
| `DescribeJobsRequest` | `src/AmazonApplicationMigrationService/Models/DescribeJobsRequest.cs` |
| `DescribeJobsResponse` | `src/AmazonApplicationMigrationService/Models/DescribeJobsResponse.cs` |
| `DescribeJobsError` | `src/AmazonApplicationMigrationService/Errors/DescribeJobsError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |

### FinalizeCutover

- **Auth**: `options.Sigv4`
- **Signature**: `FinalizeCutover(FinalizeCutoverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SourceServer`
- **Result**: `Task<ApiResult<SourceServer, FinalizeCutoverError>> FinalizeCutoverAsResult(FinalizeCutoverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<FinalizeCutoverError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FinalizeCutoverOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Jobs/FinalizeCutoverOperationRequest.cs` |
| `FinalizeCutoverRequest` | `src/AmazonApplicationMigrationService/Models/FinalizeCutoverRequest.cs` |
| `SourceServer` | `src/AmazonApplicationMigrationService/Models/SourceServer.cs` |
| `FinalizeCutoverError` | `src/AmazonApplicationMigrationService/Errors/FinalizeCutoverError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ResourceNotFoundException` | `src/AmazonApplicationMigrationService/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### StartCutover

- **Auth**: `options.Sigv4`
- **Signature**: `StartCutover(StartCutoverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartCutoverResponse`
- **Result**: `Task<ApiResult<StartCutoverResponse, StartCutoverError>> StartCutoverAsResult(StartCutoverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartCutoverError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartCutoverOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Jobs/StartCutoverOperationRequest.cs` |
| `StartCutoverRequest` | `src/AmazonApplicationMigrationService/Models/StartCutoverRequest.cs` |
| `StartCutoverResponse` | `src/AmazonApplicationMigrationService/Models/StartCutoverResponse.cs` |
| `StartCutoverError` | `src/AmazonApplicationMigrationService/Errors/StartCutoverError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### StartTest

- **Auth**: `options.Sigv4`
- **Signature**: `StartTest(StartTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartTestResponse`
- **Result**: `Task<ApiResult<StartTestResponse, StartTestError>> StartTestAsResult(StartTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartTestError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartTestOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Jobs/StartTestOperationRequest.cs` |
| `StartTestRequest` | `src/AmazonApplicationMigrationService/Models/StartTestRequest.cs` |
| `StartTestResponse` | `src/AmazonApplicationMigrationService/Models/StartTestResponse.cs` |
| `StartTestError` | `src/AmazonApplicationMigrationService/Errors/StartTestError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

### TerminateTargetInstances

- **Auth**: `options.Sigv4`
- **Signature**: `TerminateTargetInstances(TerminateTargetInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TerminateTargetInstancesResponse`
- **Result**: `Task<ApiResult<TerminateTargetInstancesResponse, TerminateTargetInstancesError>> TerminateTargetInstancesAsResult(TerminateTargetInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TerminateTargetInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUninitializedAccountException([NotNullWhen(true)] out UninitializedAccountException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TerminateTargetInstancesOperationRequest` | `src/AmazonApplicationMigrationService/Requests/Jobs/TerminateTargetInstancesOperationRequest.cs` |
| `TerminateTargetInstancesRequest` | `src/AmazonApplicationMigrationService/Models/TerminateTargetInstancesRequest.cs` |
| `TerminateTargetInstancesResponse` | `src/AmazonApplicationMigrationService/Models/TerminateTargetInstancesResponse.cs` |
| `TerminateTargetInstancesError` | `src/AmazonApplicationMigrationService/Errors/TerminateTargetInstancesError.cs` |
| `UninitializedAccountException` | `src/AmazonApplicationMigrationService/Models/UninitializedAccountException.cs` |
| `ConflictException` | `src/AmazonApplicationMigrationService/Models/ConflictException.cs` |

