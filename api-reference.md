# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonApplicationMigrationServiceClient](src/AmazonApplicationMigrationService/AmazonApplicationMigrationServiceClient.cs)

## Applications

> Source: [Applications](src/AmazonApplicationMigrationService/Api/Applications.cs)

<details>
<summary><code>Task&lt;Application&gt; ArchiveApplication(ArchiveApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Archive application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ArchiveApplication(new ArchiveApplicationOperationRequest());
    // TODO: Handle 'response' of type Application
}
catch (ApiException<ArchiveApplicationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArchiveApplicationOperationRequest](src/AmazonApplicationMigrationService/Requests/Applications/ArchiveApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Application](src/AmazonApplicationMigrationService/Models/Application.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ArchiveApplicationError](src/AmazonApplicationMigrationService/Errors/ArchiveApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateSourceServers(AssociateSourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate source servers to application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.AssociateSourceServers(new AssociateSourceServersOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateSourceServersError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateSourceServersOperationRequest](src/AmazonApplicationMigrationService/Requests/Applications/AssociateSourceServersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[AssociateSourceServersError](src/AmazonApplicationMigrationService/Errors/AssociateSourceServersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Application&gt; CreateApplication(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.CreateApplication(new CreateApplicationOperationRequest());
    // TODO: Handle 'response' of type Application
}
catch (ApiException<CreateApplicationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationOperationRequest](src/AmazonApplicationMigrationService/Requests/Applications/CreateApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Application](src/AmazonApplicationMigrationService/Models/Application.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationError](src/AmazonApplicationMigrationService/Errors/CreateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteApplication(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.DeleteApplication(new DeleteApplicationOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteApplicationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationOperationRequest](src/AmazonApplicationMigrationService/Requests/Applications/DeleteApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationError](src/AmazonApplicationMigrationService/Errors/DeleteApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateSourceServers(DisassociateSourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociate source servers from application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.DisassociateSourceServers(new DisassociateSourceServersOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateSourceServersError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateSourceServersOperationRequest](src/AmazonApplicationMigrationService/Requests/Applications/DisassociateSourceServersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DisassociateSourceServersError](src/AmazonApplicationMigrationService/Errors/DisassociateSourceServersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListApplicationsResponse&gt; ListApplications(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all applications or multiple applications by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListApplications(new ListApplicationsOperationRequest());
    // TODO: Handle 'response' of type ListApplicationsResponse
}
catch (ApiException<ListApplicationsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationsOperationRequest](src/AmazonApplicationMigrationService/Requests/Applications/ListApplicationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListApplicationsResponse](src/AmazonApplicationMigrationService/Models/ListApplicationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListApplicationsError](src/AmazonApplicationMigrationService/Errors/ListApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Application&gt; UnarchiveApplication(UnarchiveApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unarchive application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.UnarchiveApplication(new UnarchiveApplicationOperationRequest());
    // TODO: Handle 'response' of type Application
}
catch (ApiException<UnarchiveApplicationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnarchiveApplicationOperationRequest](src/AmazonApplicationMigrationService/Requests/Applications/UnarchiveApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Application](src/AmazonApplicationMigrationService/Models/Application.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UnarchiveApplicationError](src/AmazonApplicationMigrationService/Errors/UnarchiveApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Application&gt; UpdateApplication(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.UpdateApplication(new UpdateApplicationOperationRequest());
    // TODO: Handle 'response' of type Application
}
catch (ApiException<UpdateApplicationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplicationOperationRequest](src/AmazonApplicationMigrationService/Requests/Applications/UpdateApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Application](src/AmazonApplicationMigrationService/Models/Application.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateApplicationError](src/AmazonApplicationMigrationService/Errors/UpdateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Exports

> Source: [Exports](src/AmazonApplicationMigrationService/Api/Exports.cs)

<details>
<summary><code>Task&lt;ListExportErrorsResponse&gt; ListExportErrors(ListExportErrorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List export errors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Exports.ListExportErrors(new ListExportErrorsOperationRequest());
    // TODO: Handle 'response' of type ListExportErrorsResponse
}
catch (ApiException<ListExportErrorsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListExportErrorsOperationRequest](src/AmazonApplicationMigrationService/Requests/Exports/ListExportErrorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListExportErrorsResponse](src/AmazonApplicationMigrationService/Models/ListExportErrorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListExportErrorsError](src/AmazonApplicationMigrationService/Errors/ListExportErrorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AmazonApplicationMigrationService/Api/Jobs.cs)

<details>
<summary><code>Task&lt;DescribeJobLogItemsResponse&gt; DescribeJobLogItems(DescribeJobLogItemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed job log items with paging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DescribeJobLogItems(new DescribeJobLogItemsOperationRequest());
    // TODO: Handle 'response' of type DescribeJobLogItemsResponse
}
catch (ApiException<DescribeJobLogItemsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobLogItemsOperationRequest](src/AmazonApplicationMigrationService/Requests/Jobs/DescribeJobLogItemsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobLogItemsResponse](src/AmazonApplicationMigrationService/Models/DescribeJobLogItemsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DescribeJobLogItemsError](src/AmazonApplicationMigrationService/Errors/DescribeJobLogItemsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobsResponse&gt; DescribeJobs(DescribeJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of Jobs. Use the jobIDs and fromDate and toDate filters to limit which jobs are returned. The response is sorted by creationDateTime - latest date first. Jobs are normally created by the StartTest, StartCutover, and TerminateTargetInstances APIs. Jobs are also created by DiagnosticLaunch and TerminateDiagnosticInstances, which are APIs available only to *Support* and only used in response to relevant support tickets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DescribeJobs(new DescribeJobsOperationRequest());
    // TODO: Handle 'response' of type DescribeJobsResponse
}
catch (ApiException<DescribeJobsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobsOperationRequest](src/AmazonApplicationMigrationService/Requests/Jobs/DescribeJobsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobsResponse](src/AmazonApplicationMigrationService/Models/DescribeJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DescribeJobsError](src/AmazonApplicationMigrationService/Errors/DescribeJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; FinalizeCutover(FinalizeCutoverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Finalizes the cutover immediately for specific Source Servers. All AWS resources created by Application Migration Service for enabling the replication of these source servers will be terminated / deleted within 90 minutes. Launched Test or Cutover instances will NOT be terminated. The AWS Replication Agent will receive a command to uninstall itself (within 10 minutes). The following properties of the SourceServer will be changed immediately: dataReplicationInfo.dataReplicationState will be changed to DISCONNECTED; The SourceServer.lifeCycle.state will be changed to CUTOVER; The totalStorageBytes property for each of dataReplicationInfo.replicatedDisks will be set to zero; dataReplicationInfo.lagDuration and dataReplicationInfo.etaDateTime will be nullified.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.FinalizeCutover(new FinalizeCutoverOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<FinalizeCutoverError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[FinalizeCutoverOperationRequest](src/AmazonApplicationMigrationService/Requests/Jobs/FinalizeCutoverOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[FinalizeCutoverError](src/AmazonApplicationMigrationService/Errors/FinalizeCutoverError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartCutoverResponse&gt; StartCutover(StartCutoverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Launches a Cutover Instance for specific Source Servers. This command starts a LAUNCH job whose initiatedBy property is StartCutover and changes the SourceServer.lifeCycle.state property to CUTTING_OVER.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.StartCutover(new StartCutoverOperationRequest());
    // TODO: Handle 'response' of type StartCutoverResponse
}
catch (ApiException<StartCutoverError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartCutoverOperationRequest](src/AmazonApplicationMigrationService/Requests/Jobs/StartCutoverOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartCutoverResponse](src/AmazonApplicationMigrationService/Models/StartCutoverResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartCutoverError](src/AmazonApplicationMigrationService/Errors/StartCutoverError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartTestResponse&gt; StartTest(StartTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Launches a Test Instance for specific Source Servers. This command starts a LAUNCH job whose initiatedBy property is StartTest and changes the SourceServer.lifeCycle.state property to TESTING.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.StartTest(new StartTestOperationRequest());
    // TODO: Handle 'response' of type StartTestResponse
}
catch (ApiException<StartTestError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartTestOperationRequest](src/AmazonApplicationMigrationService/Requests/Jobs/StartTestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartTestResponse](src/AmazonApplicationMigrationService/Models/StartTestResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartTestError](src/AmazonApplicationMigrationService/Errors/StartTestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TerminateTargetInstancesResponse&gt; TerminateTargetInstances(TerminateTargetInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a job that terminates specific launched EC2 Test and Cutover instances. This command will not work for any Source Server with a lifecycle.state of TESTING, CUTTING_OVER, or CUTOVER.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.TerminateTargetInstances(new TerminateTargetInstancesOperationRequest());
    // TODO: Handle 'response' of type TerminateTargetInstancesResponse
}
catch (ApiException<TerminateTargetInstancesError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TerminateTargetInstancesOperationRequest](src/AmazonApplicationMigrationService/Requests/Jobs/TerminateTargetInstancesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TerminateTargetInstancesResponse](src/AmazonApplicationMigrationService/Models/TerminateTargetInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[TerminateTargetInstancesError](src/AmazonApplicationMigrationService/Errors/TerminateTargetInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Launch

> Source: [Launch](src/AmazonApplicationMigrationService/Api/Launch.cs)

<details>
<summary><code>Task&lt;LaunchConfigurationTemplate&gt; CreateLaunchConfigurationTemplate(CreateLaunchConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Launch Configuration Template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Launch.CreateLaunchConfigurationTemplate(
        new CreateLaunchConfigurationTemplateOperationRequest());
    // TODO: Handle 'response' of type LaunchConfigurationTemplate
}
catch (ApiException<CreateLaunchConfigurationTemplateError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLaunchConfigurationTemplateOperationRequest](src/AmazonApplicationMigrationService/Requests/Launch/CreateLaunchConfigurationTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LaunchConfigurationTemplate](src/AmazonApplicationMigrationService/Models/LaunchConfigurationTemplate.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[CreateLaunchConfigurationTemplateError](src/AmazonApplicationMigrationService/Errors/CreateLaunchConfigurationTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLaunchConfigurationTemplate(DeleteLaunchConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a single Launch Configuration Template by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Launch.DeleteLaunchConfigurationTemplate(
        new DeleteLaunchConfigurationTemplateOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteLaunchConfigurationTemplateError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLaunchConfigurationTemplateOperationRequest](src/AmazonApplicationMigrationService/Requests/Launch/DeleteLaunchConfigurationTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DeleteLaunchConfigurationTemplateError](src/AmazonApplicationMigrationService/Errors/DeleteLaunchConfigurationTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeLaunchConfigurationTemplatesResponse&gt; DescribeLaunchConfigurationTemplates(DescribeLaunchConfigurationTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all Launch Configuration Templates, filtered by Launch Configuration Template IDs

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Launch.DescribeLaunchConfigurationTemplates(
        new DescribeLaunchConfigurationTemplatesOperationRequest());
    // TODO: Handle 'response' of type DescribeLaunchConfigurationTemplatesResponse
}
catch (ApiException<DescribeLaunchConfigurationTemplatesError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLaunchConfigurationTemplatesOperationRequest](src/AmazonApplicationMigrationService/Requests/Launch/DescribeLaunchConfigurationTemplatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeLaunchConfigurationTemplatesResponse](src/AmazonApplicationMigrationService/Models/DescribeLaunchConfigurationTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DescribeLaunchConfigurationTemplatesError](src/AmazonApplicationMigrationService/Errors/DescribeLaunchConfigurationTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;LaunchConfiguration&gt; GetLaunchConfiguration(GetLaunchConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all LaunchConfigurations available, filtered by Source Server IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Launch.GetLaunchConfiguration(new GetLaunchConfigurationOperationRequest());
    // TODO: Handle 'response' of type LaunchConfiguration
}
catch (ApiException<GetLaunchConfigurationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLaunchConfigurationOperationRequest](src/AmazonApplicationMigrationService/Requests/Launch/GetLaunchConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LaunchConfiguration](src/AmazonApplicationMigrationService/Models/LaunchConfiguration.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[GetLaunchConfigurationError](src/AmazonApplicationMigrationService/Errors/GetLaunchConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;LaunchConfiguration&gt; UpdateLaunchConfiguration(UpdateLaunchConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates multiple LaunchConfigurations by Source Server ID. bootMode valid values are LEGACY_BIOS | UEFI | USE_SOURCE

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Launch.UpdateLaunchConfiguration(new UpdateLaunchConfigurationOperationRequest());
    // TODO: Handle 'response' of type LaunchConfiguration
}
catch (ApiException<UpdateLaunchConfigurationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLaunchConfigurationOperationRequest](src/AmazonApplicationMigrationService/Requests/Launch/UpdateLaunchConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LaunchConfiguration](src/AmazonApplicationMigrationService/Models/LaunchConfiguration.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateLaunchConfigurationError](src/AmazonApplicationMigrationService/Errors/UpdateLaunchConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;LaunchConfigurationTemplate&gt; UpdateLaunchConfigurationTemplate(UpdateLaunchConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Launch Configuration Template by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Launch.UpdateLaunchConfigurationTemplate(
        new UpdateLaunchConfigurationTemplateOperationRequest());
    // TODO: Handle 'response' of type LaunchConfigurationTemplate
}
catch (ApiException<UpdateLaunchConfigurationTemplateError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLaunchConfigurationTemplateOperationRequest](src/AmazonApplicationMigrationService/Requests/Launch/UpdateLaunchConfigurationTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LaunchConfigurationTemplate](src/AmazonApplicationMigrationService/Models/LaunchConfigurationTemplate.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateLaunchConfigurationTemplateError](src/AmazonApplicationMigrationService/Errors/UpdateLaunchConfigurationTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LifecycleHooks

> Source: [LifecycleHooks](src/AmazonApplicationMigrationService/Api/LifecycleHooks.cs)

<details>
<summary><code>Task&lt;ListSourceServerActionsResponse&gt; ListSourceServerActions(ListSourceServerActionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List source server post migration custom actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LifecycleHooks.ListSourceServerActions(new ListSourceServerActionsOperationRequest());
    // TODO: Handle 'response' of type ListSourceServerActionsResponse
}
catch (ApiException<ListSourceServerActionsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSourceServerActionsOperationRequest](src/AmazonApplicationMigrationService/Requests/LifecycleHooks/ListSourceServerActionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSourceServerActionsResponse](src/AmazonApplicationMigrationService/Models/ListSourceServerActionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListSourceServerActionsError](src/AmazonApplicationMigrationService/Errors/ListSourceServerActionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTemplateActionsResponse&gt; ListTemplateActions(ListTemplateActionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List template post migration custom actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LifecycleHooks.ListTemplateActions(new ListTemplateActionsOperationRequest());
    // TODO: Handle 'response' of type ListTemplateActionsResponse
}
catch (ApiException<ListTemplateActionsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTemplateActionsOperationRequest](src/AmazonApplicationMigrationService/Requests/LifecycleHooks/ListTemplateActionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTemplateActionsResponse](src/AmazonApplicationMigrationService/Models/ListTemplateActionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListTemplateActionsError](src/AmazonApplicationMigrationService/Errors/ListTemplateActionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## NetworkMigration

> Source: [NetworkMigration](src/AmazonApplicationMigrationService/Api/NetworkMigration.cs)

<details>
<summary><code>Task&lt;NetworkMigrationDefinition&gt; CreateNetworkMigrationDefinition(CreateNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new network migration definition that specifies the source and target network configuration for a migration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.CreateNetworkMigrationDefinition(
        new CreateNetworkMigrationDefinitionRequest
        {
            Body = new NetworkMigrationCreateNetworkMigrationDefinitionRequest
            {
                Name = "network1",
                Description = "network 1 description",
                SourceConfigurations = [
                    new SourceConfiguration
                    {
                        SourceEnvironment = "NSX",
                        SourceS3Configuration = new SourceS3Configuration
                        {
                            S3Bucket = "source_bucket",
                            S3BucketOwner = "012345678901",
                            S3Key = "source_key",
                        },
                    },
                ],
                TargetS3Configuration = new TargetS3Configuration
                {
                    S3Bucket = "target_bucket",
                    S3BucketOwner = "012345678901",
                },
                TargetNetwork = new TargetNetwork { Topology = "ISOLATED_VPC", InboundCidr = "192.168.1.0/24" },
                TargetDeployment = "SINGLE_ACCOUNT",
            },
        });
    // TODO: Handle 'response' of type NetworkMigrationDefinition
}
catch (ApiException<CreateNetworkMigrationDefinitionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNetworkMigrationDefinitionRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/CreateNetworkMigrationDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NetworkMigrationDefinition](src/AmazonApplicationMigrationService/Models/NetworkMigrationDefinition.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[CreateNetworkMigrationDefinitionError](src/AmazonApplicationMigrationService/Errors/CreateNetworkMigrationDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteNetworkMigrationDefinition(DeleteNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a network migration definition. This operation removes the migration definition and all associated metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.DeleteNetworkMigrationDefinition(
        new DeleteNetworkMigrationDefinitionRequest
        {
            Body = new NetworkMigrationDeleteNetworkMigrationDefinitionRequest
            {
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteNetworkMigrationDefinitionError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNetworkMigrationDefinitionRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/DeleteNetworkMigrationDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DeleteNetworkMigrationDefinitionError](src/AmazonApplicationMigrationService/Errors/DeleteNetworkMigrationDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NetworkMigrationDefinition&gt; GetNetworkMigrationDefinition(GetNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the details of a network migration definition including source and target configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.GetNetworkMigrationDefinition(new GetNetworkMigrationDefinitionRequest
    {
        Body = new NetworkMigrationGetNetworkMigrationDefinitionRequest
        {
            NetworkMigrationDefinitionId = "nmd-01234567891234567",
        },
    });
    // TODO: Handle 'response' of type NetworkMigrationDefinition
}
catch (ApiException<GetNetworkMigrationDefinitionError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNetworkMigrationDefinitionRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/GetNetworkMigrationDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NetworkMigrationDefinition](src/AmazonApplicationMigrationService/Models/NetworkMigrationDefinition.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[GetNetworkMigrationDefinitionError](src/AmazonApplicationMigrationService/Errors/GetNetworkMigrationDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetNetworkMigrationMapperSegmentConstructResponse&gt; GetNetworkMigrationMapperSegmentConstruct(GetNetworkMigrationMapperSegmentConstructRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific construct within a mapper segment, including its properties and configuration data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.GetNetworkMigrationMapperSegmentConstruct(
        new GetNetworkMigrationMapperSegmentConstructRequest
        {
            Body = new NetworkMigrationGetNetworkMigrationMapperSegmentConstructRequest
            {
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                SegmentId = "12345678-abcd-abcd-efab-0123456789ab",
                ConstructId = "abc45678-abcd-abcd-efab-012345678abc",
            },
        });
    // TODO: Handle 'response' of type GetNetworkMigrationMapperSegmentConstructResponse
}
catch (ApiException<GetNetworkMigrationMapperSegmentConstructError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNetworkMigrationMapperSegmentConstructRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/GetNetworkMigrationMapperSegmentConstructRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetNetworkMigrationMapperSegmentConstructResponse](src/AmazonApplicationMigrationService/Models/GetNetworkMigrationMapperSegmentConstructResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[GetNetworkMigrationMapperSegmentConstructError](src/AmazonApplicationMigrationService/Errors/GetNetworkMigrationMapperSegmentConstructError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListImportFileEnrichmentsResponse&gt; ListImportFileEnrichments(ListImportFileEnrichmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists import file enrichment jobs with optional filtering by job IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListImportFileEnrichments(new ListImportFileEnrichmentsRequest
    {
        Body = new NetworkMigrationListImportFileEnrichmentsRequest
        {
            Filters = new ListImportFileEnrichmentsFilters { JobIDs = ["01234567-abcd-abcd-efab-0123456789ab"] },
            MaxResults = 10,
        },
    });
    // TODO: Handle 'response' of type ListImportFileEnrichmentsResponse
}
catch (ApiException<ListImportFileEnrichmentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListImportFileEnrichmentsRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListImportFileEnrichmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListImportFileEnrichmentsResponse](src/AmazonApplicationMigrationService/Models/ListImportFileEnrichmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListImportFileEnrichmentsError](src/AmazonApplicationMigrationService/Errors/ListImportFileEnrichmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationAnalysesResponse&gt; ListNetworkMigrationAnalyses(ListNetworkMigrationAnalysesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists network migration analysis jobs for a specified execution. Returns information about analysis job status and results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationAnalyses(new ListNetworkMigrationAnalysesRequest
    {
        Body = new NetworkMigrationListNetworkMigrationAnalysesRequest
        {
            NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
            NetworkMigrationDefinitionId = "nmd-01234567891234567",
        },
    });
    // TODO: Handle 'response' of type ListNetworkMigrationAnalysesResponse
}
catch (ApiException<ListNetworkMigrationAnalysesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationAnalysesRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationAnalysesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationAnalysesResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationAnalysesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationAnalysesError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationAnalysesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationAnalysisResultsResponse&gt; ListNetworkMigrationAnalysisResults(ListNetworkMigrationAnalysisResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the results of network migration analyses, showing connectivity and compatibility findings for migrated resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationAnalysisResults(
        new ListNetworkMigrationAnalysisResultsRequest
        {
            Body = new NetworkMigrationListNetworkMigrationAnalysisResultsRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type ListNetworkMigrationAnalysisResultsResponse
}
catch (ApiException<ListNetworkMigrationAnalysisResultsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationAnalysisResultsRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationAnalysisResultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationAnalysisResultsResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationAnalysisResultsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationAnalysisResultsError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationAnalysisResultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationCodeGenerationSegmentsResponse&gt; ListNetworkMigrationCodeGenerationSegments(ListNetworkMigrationCodeGenerationSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists code generation segments, which represent individual infrastructure components generated as code templates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationCodeGenerationSegments(
        new ListNetworkMigrationCodeGenerationSegmentsRequest
        {
            Body = new NetworkMigrationListNetworkMigrationCodeGenerationSegmentsRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type ListNetworkMigrationCodeGenerationSegmentsResponse
}
catch (ApiException<ListNetworkMigrationCodeGenerationSegmentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationCodeGenerationSegmentsRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationCodeGenerationSegmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationCodeGenerationSegmentsResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationCodeGenerationSegmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationCodeGenerationSegmentsError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationCodeGenerationSegmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationCodeGenerationsResponse&gt; ListNetworkMigrationCodeGenerations(ListNetworkMigrationCodeGenerationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists network migration code generation jobs, which convert network mappings into infrastructure-as-code templates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationCodeGenerations(
        new ListNetworkMigrationCodeGenerationsRequest
        {
            Body = new NetworkMigrationListNetworkMigrationCodeGenerationsRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type ListNetworkMigrationCodeGenerationsResponse
}
catch (ApiException<ListNetworkMigrationCodeGenerationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationCodeGenerationsRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationCodeGenerationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationCodeGenerationsResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationCodeGenerationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationCodeGenerationsError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationCodeGenerationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationDefinitionsResponse&gt; ListNetworkMigrationDefinitions(ListNetworkMigrationDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all network migration definitions in the account, with optional filtering.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationDefinitions(
        new ListNetworkMigrationDefinitionsRequest
        {
            Body = new NetworkMigrationListNetworkMigrationDefinitionsRequest
            {
                Filters = new ListNetworkMigrationDefinitionsRequestFilters
                {
                    NetworkMigrationDefinitionIDs = ["nmd-01234567891234567"],
                },
            },
        });
    // TODO: Handle 'response' of type ListNetworkMigrationDefinitionsResponse
}
catch (ApiException<ListNetworkMigrationDefinitionsError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationDefinitionsRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationDefinitionsResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationDefinitionsError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationDefinitionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationDeployedStacksResponse&gt; ListNetworkMigrationDeployedStacks(ListNetworkMigrationDeployedStacksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists CloudFormation stacks that have been deployed as part of the network migration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationDeployedStacks(
        new ListNetworkMigrationDeployedStacksRequest
        {
            Body = new NetworkMigrationListNetworkMigrationDeployedStacksRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type ListNetworkMigrationDeployedStacksResponse
}
catch (ApiException<ListNetworkMigrationDeployedStacksError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationDeployedStacksRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationDeployedStacksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationDeployedStacksResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationDeployedStacksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationDeployedStacksError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationDeployedStacksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationDeployerJobResponse&gt; ListNetworkMigrationDeployments(ListNetworkMigrationDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists network migration deployment jobs and their current status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationDeployments(
        new ListNetworkMigrationDeploymentsRequest
        {
            Body = new NetworkMigrationListNetworkMigrationDeploymentsRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type ListNetworkMigrationDeployerJobResponse
}
catch (ApiException<ListNetworkMigrationDeploymentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationDeploymentsRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationDeploymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationDeployerJobResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationDeployerJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationDeploymentsError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationDeploymentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationExecutionsResponse&gt; ListNetworkMigrationExecutions(ListNetworkMigrationExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists network migration execution instances for a given definition, showing the status and progress of each execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationExecutions(
        new ListNetworkMigrationExecutionsRequest
        {
            Body = new NetworkMigrationListNetworkMigrationExecutionsRequest
            {
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type ListNetworkMigrationExecutionsResponse
}
catch (ApiException<ListNetworkMigrationExecutionsError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationExecutionsRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationExecutionsResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationExecutionsError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationMapperSegmentConstructsResponse&gt; ListNetworkMigrationMapperSegmentConstructs(ListNetworkMigrationMapperSegmentConstructsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists constructs within a mapper segment, representing individual infrastructure components like VPCs, subnets, or security groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationMapperSegmentConstructs(
        new ListNetworkMigrationMapperSegmentConstructsRequest
        {
            Body = new NetworkMigrationListNetworkMigrationMapperSegmentConstructsRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
                SegmentId = "12345678-abcd-abcd-efab-0123456789ab",
            },
        });
    // TODO: Handle 'response' of type ListNetworkMigrationMapperSegmentConstructsResponse
}
catch (ApiException<ListNetworkMigrationMapperSegmentConstructsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationMapperSegmentConstructsRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationMapperSegmentConstructsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationMapperSegmentConstructsResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationMapperSegmentConstructsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationMapperSegmentConstructsError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationMapperSegmentConstructsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationMapperSegmentsResponse&gt; ListNetworkMigrationMapperSegments(ListNetworkMigrationMapperSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists mapper segments, which represent logical groupings of network resources to be migrated together.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationMapperSegments(
        new ListNetworkMigrationMapperSegmentsRequest
        {
            Body = new NetworkMigrationListNetworkMigrationMapperSegmentsRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type ListNetworkMigrationMapperSegmentsResponse
}
catch (ApiException<ListNetworkMigrationMapperSegmentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationMapperSegmentsRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationMapperSegmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationMapperSegmentsResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationMapperSegmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationMapperSegmentsError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationMapperSegmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationMappingUpdatesResponse&gt; ListNetworkMigrationMappingUpdates(ListNetworkMigrationMappingUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists mapping update jobs, which apply customer modifications to the generated network mappings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationMappingUpdates(
        new ListNetworkMigrationMappingUpdatesRequest
        {
            Body = new NetworkMigrationListNetworkMigrationMappingUpdatesRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type ListNetworkMigrationMappingUpdatesResponse
}
catch (ApiException<ListNetworkMigrationMappingUpdatesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationMappingUpdatesRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationMappingUpdatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationMappingUpdatesResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationMappingUpdatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationMappingUpdatesError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationMappingUpdatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNetworkMigrationMappingsResponse&gt; ListNetworkMigrationMappings(ListNetworkMigrationMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists network migration mapping jobs, which analyze and create relationships between source and target network resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.ListNetworkMigrationMappings(new ListNetworkMigrationMappingsRequest
    {
        Body = new NetworkMigrationListNetworkMigrationMappingsRequest
        {
            NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
            NetworkMigrationDefinitionId = "nmd-01234567891234567",
        },
    });
    // TODO: Handle 'response' of type ListNetworkMigrationMappingsResponse
}
catch (ApiException<ListNetworkMigrationMappingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNetworkMigrationMappingsRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/ListNetworkMigrationMappingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNetworkMigrationMappingsResponse](src/AmazonApplicationMigrationService/Models/ListNetworkMigrationMappingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListNetworkMigrationMappingsError](src/AmazonApplicationMigrationService/Errors/ListNetworkMigrationMappingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartImportFileEnrichmentResponse&gt; StartImportFileEnrichment(StartImportFileEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an import file enrichment job to process and enrich network migration import files with additional metadata and IP assignment strategies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.StartImportFileEnrichment(new StartImportFileEnrichmentRequest
    {
        Body = new NetworkMigrationStartImportFileEnrichmentRequest
        {
            S3BucketSource = new EnrichmentSourceS3Configuration
            {
                S3Bucket = "my-source-bucket",
                S3BucketOwner = "123456789012",
                S3Key = "imports/source-file.csv",
            },
            S3BucketTarget = new EnrichmentTargetS3Configuration
            {
                S3Bucket = "my-target-bucket",
                S3BucketOwner = "123456789012",
                S3Key = "enriched/output.csv",
            },
            IpAssignmentStrategy = "STATIC",
        },
    });
    // TODO: Handle 'response' of type StartImportFileEnrichmentResponse
}
catch (ApiException<StartImportFileEnrichmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartImportFileEnrichmentRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartImportFileEnrichmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartImportFileEnrichmentResponse](src/AmazonApplicationMigrationService/Models/StartImportFileEnrichmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartImportFileEnrichmentError](src/AmazonApplicationMigrationService/Errors/StartImportFileEnrichmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartNetworkMigrationAnalysisResponse&gt; StartNetworkMigrationAnalysis(StartNetworkMigrationAnalysisRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a network migration analysis job to evaluate connectivity and compatibility of the migration mappings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.StartNetworkMigrationAnalysis(new StartNetworkMigrationAnalysisRequest
    {
        Body = new NetworkMigrationStartNetworkMigrationAnalysisRequest
        {
            NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
            NetworkMigrationDefinitionId = "nmd-01234567891234567",
        },
    });
    // TODO: Handle 'response' of type StartNetworkMigrationAnalysisResponse
}
catch (ApiException<StartNetworkMigrationAnalysisError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNetworkMigrationAnalysisRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartNetworkMigrationAnalysisRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartNetworkMigrationAnalysisResponse](src/AmazonApplicationMigrationService/Models/StartNetworkMigrationAnalysisResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartNetworkMigrationAnalysisError](src/AmazonApplicationMigrationService/Errors/StartNetworkMigrationAnalysisError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartNetworkMigrationCodeGenerationResponse&gt; StartNetworkMigrationCodeGeneration(StartNetworkMigrationCodeGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a code generation job to convert network migration mappings into infrastructure-as-code templates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.StartNetworkMigrationCodeGeneration(
        new StartNetworkMigrationCodeGenerationRequest
        {
            Body = new NetworkMigrationStartNetworkMigrationCodeGenerationRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type StartNetworkMigrationCodeGenerationResponse
}
catch (ApiException<StartNetworkMigrationCodeGenerationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNetworkMigrationCodeGenerationRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartNetworkMigrationCodeGenerationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartNetworkMigrationCodeGenerationResponse](src/AmazonApplicationMigrationService/Models/StartNetworkMigrationCodeGenerationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartNetworkMigrationCodeGenerationError](src/AmazonApplicationMigrationService/Errors/StartNetworkMigrationCodeGenerationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartNetworkMigrationDeployerJobResponse&gt; StartNetworkMigrationDeployment(StartNetworkMigrationDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a deployment job to create the target network infrastructure based on the generated code templates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.StartNetworkMigrationDeployment(
        new StartNetworkMigrationDeploymentRequest
        {
            Body = new NetworkMigrationStartNetworkMigrationDeploymentRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
            },
        });
    // TODO: Handle 'response' of type StartNetworkMigrationDeployerJobResponse
}
catch (ApiException<StartNetworkMigrationDeploymentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNetworkMigrationDeploymentRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartNetworkMigrationDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartNetworkMigrationDeployerJobResponse](src/AmazonApplicationMigrationService/Models/StartNetworkMigrationDeployerJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartNetworkMigrationDeploymentError](src/AmazonApplicationMigrationService/Errors/StartNetworkMigrationDeploymentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartNetworkMigrationMappingResponse&gt; StartNetworkMigrationMapping(StartNetworkMigrationMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the network migration mapping process for a given network migration execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.StartNetworkMigrationMapping(new StartNetworkMigrationMappingRequest
    {
        Body = new NetworkMigrationStartNetworkMigrationMappingRequest
        {
            NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
            NetworkMigrationDefinitionId = "nmd-01234567891234567",
        },
    });
    // TODO: Handle 'response' of type StartNetworkMigrationMappingResponse
}
catch (ApiException<StartNetworkMigrationMappingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNetworkMigrationMappingRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartNetworkMigrationMappingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartNetworkMigrationMappingResponse](src/AmazonApplicationMigrationService/Models/StartNetworkMigrationMappingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartNetworkMigrationMappingError](src/AmazonApplicationMigrationService/Errors/StartNetworkMigrationMappingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartNetworkMigrationMappingUpdateResponse&gt; StartNetworkMigrationMappingUpdate(StartNetworkMigrationMappingUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a job to apply customer modifications to network migration mappings, such as changing properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.StartNetworkMigrationMappingUpdate(
        new StartNetworkMigrationMappingUpdateRequest
        {
            Body = new NetworkMigrationStartNetworkMigrationMappingUpdateRequest
            {
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
                Constructs = [
                    new StartNetworkMigrationMappingUpdateConstruct
                    {
                        SegmentId = "12345678-abcd-abcd-efab-0123456789ab",
                        ConstructId = "abc45678-abcd-abcd-efab-012345678abc",
                        ConstructType = "AWS::EC2::VPC",
                        Operation = new OperationUnion
                        {
                            Update = new UpdateOperation
                            {
                                Properties = new Dictionary<string, string> { ["CidrBlock"] = "10.31.0.0/22" },
                            },
                        },
                    },
                ],
                Segments = [
                    new StartNetworkMigrationMappingUpdateSegment
                    {
                        SegmentId = "12345678-abcd-abcd-efab-0123456789ab",
                        TargetAccount = "234567890123",
                        ScopeTags = new Dictionary<string, string> { ["key1"] = "val1", ["key2"] = "val2" },
                    },
                ],
            },
        });
    // TODO: Handle 'response' of type StartNetworkMigrationMappingUpdateResponse
}
catch (ApiException<StartNetworkMigrationMappingUpdateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartNetworkMigrationMappingUpdateRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/StartNetworkMigrationMappingUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartNetworkMigrationMappingUpdateResponse](src/AmazonApplicationMigrationService/Models/StartNetworkMigrationMappingUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartNetworkMigrationMappingUpdateError](src/AmazonApplicationMigrationService/Errors/StartNetworkMigrationMappingUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NetworkMigrationDefinition&gt; UpdateNetworkMigrationDefinition(UpdateNetworkMigrationDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing network migration definition with new source or target configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.UpdateNetworkMigrationDefinition(
        new UpdateNetworkMigrationDefinitionRequest
        {
            Body = new NetworkMigrationUpdateNetworkMigrationDefinitionRequest
            {
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
                Name = "network1",
                Description = "network 1 description",
                SourceConfigurations = [
                    new SourceConfiguration
                    {
                        SourceEnvironment = "NSX",
                        SourceS3Configuration = new SourceS3Configuration
                        {
                            S3Bucket = "source_bucket",
                            S3BucketOwner = "012345678901",
                            S3Key = "source_key",
                        },
                    },
                ],
                TargetS3Configuration = new TargetS3ConfigurationUpdate
                {
                    S3Bucket = "target_bucket",
                    S3BucketOwner = "012345678901",
                },
                TargetNetwork = new TargetNetworkUpdate { Topology = "ISOLATED_VPC", InboundCidr = "192.168.1.0/24" },
            },
        });
    // TODO: Handle 'response' of type NetworkMigrationDefinition
}
catch (ApiException<UpdateNetworkMigrationDefinitionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNetworkMigrationDefinitionRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/UpdateNetworkMigrationDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NetworkMigrationDefinition](src/AmazonApplicationMigrationService/Models/NetworkMigrationDefinition.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateNetworkMigrationDefinitionError](src/AmazonApplicationMigrationService/Errors/UpdateNetworkMigrationDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NetworkMigrationMapperSegment&gt; UpdateNetworkMigrationMapperSegment(UpdateNetworkMigrationMapperSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a mapper segment's configuration, such as changing its scope tags.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NetworkMigration.UpdateNetworkMigrationMapperSegment(
        new UpdateNetworkMigrationMapperSegmentRequest
        {
            Body = new NetworkMigrationUpdateNetworkMigrationMapperSegmentRequest
            {
                NetworkMigrationDefinitionId = "nmd-01234567891234567",
                NetworkMigrationExecutionId = "01234567-abcd-abcd-abcd-0123456789ab",
                SegmentId = "12345678-abcd-abcd-efab-0123456789ab",
            },
        });
    // TODO: Handle 'response' of type NetworkMigrationMapperSegment
}
catch (ApiException<UpdateNetworkMigrationMapperSegmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNetworkMigrationMapperSegmentRequest](src/AmazonApplicationMigrationService/Requests/NetworkMigration/UpdateNetworkMigrationMapperSegmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NetworkMigrationMapperSegment](src/AmazonApplicationMigrationService/Models/NetworkMigrationMapperSegment.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateNetworkMigrationMapperSegmentError](src/AmazonApplicationMigrationService/Errors/UpdateNetworkMigrationMapperSegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonApplicationMigrationService/Api/Operations.cs)

<details>
<summary><code>Task&lt;Wave&gt; ArchiveWave(ArchiveWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Archive wave.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ArchiveWave(new ArchiveWaveOperationRequest());
    // TODO: Handle 'response' of type Wave
}
catch (ApiException<ArchiveWaveError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArchiveWaveOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/ArchiveWaveOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Wave](src/AmazonApplicationMigrationService/Models/Wave.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ArchiveWaveError](src/AmazonApplicationMigrationService/Errors/ArchiveWaveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; ChangeServerLifeCycleState(ChangeServerLifeCycleStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the user to set the SourceServer.LifeCycle.state property for specific Source Server IDs to one of the following: READY_FOR_TEST or READY_FOR_CUTOVER. This command only works if the Source Server is already launchable (dataReplicationInfo.lagDuration is not null.)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ChangeServerLifeCycleState(new ChangeServerLifeCycleStateOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<ChangeServerLifeCycleStateError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ChangeServerLifeCycleStateOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/ChangeServerLifeCycleStateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ChangeServerLifeCycleStateError](src/AmazonApplicationMigrationService/Errors/ChangeServerLifeCycleStateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Connector&gt; CreateConnector(CreateConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateConnector(new CreateConnectorOperationRequest());
    // TODO: Handle 'response' of type Connector
}
catch (ApiException<CreateConnectorError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectorOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/CreateConnectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Connector](src/AmazonApplicationMigrationService/Models/Connector.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[CreateConnectorError](src/AmazonApplicationMigrationService/Errors/CreateConnectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteConnector(DeleteConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete Connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteConnector(new DeleteConnectorOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteConnectorError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectorOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/DeleteConnectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectorError](src/AmazonApplicationMigrationService/Errors/DeleteConnectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteJob(DeleteJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a single Job by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteJob(new DeleteJobOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteJobError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/DeleteJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DeleteJobError](src/AmazonApplicationMigrationService/Errors/DeleteJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteVcenterClient(DeleteVcenterClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a given vCenter client by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteVcenterClient(new DeleteVcenterClientOperationRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteVcenterClientError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVcenterClientOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/DeleteVcenterClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DeleteVcenterClientError](src/AmazonApplicationMigrationService/Errors/DeleteVcenterClientError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateApplications(DisassociateApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociate applications from wave.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisassociateApplications(new DisassociateApplicationsOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateApplicationsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateApplicationsOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/DisassociateApplicationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DisassociateApplicationsError](src/AmazonApplicationMigrationService/Errors/DisassociateApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectorsResponse&gt; ListConnectors(ListConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Connectors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListConnectors(new ListConnectorsOperationRequest());
    // TODO: Handle 'response' of type ListConnectorsResponse
}
catch (ApiException<ListConnectorsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectorsOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/ListConnectorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectorsResponse](src/AmazonApplicationMigrationService/Models/ListConnectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListConnectorsError](src/AmazonApplicationMigrationService/Errors/ListConnectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListExportsResponse&gt; ListExports(ListExportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List exports.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListExports(new ListExportsOperationRequest());
    // TODO: Handle 'response' of type ListExportsResponse
}
catch (ApiException<ListExportsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListExportsOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/ListExportsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListExportsResponse](src/AmazonApplicationMigrationService/Models/ListExportsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListExportsError](src/AmazonApplicationMigrationService/Errors/ListExportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListImportErrorsResponse&gt; ListImportErrors(ListImportErrorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List import errors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListImportErrors(new ListImportErrorsOperationRequest());
    // TODO: Handle 'response' of type ListImportErrorsResponse
}
catch (ApiException<ListImportErrorsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListImportErrorsOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/ListImportErrorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListImportErrorsResponse](src/AmazonApplicationMigrationService/Models/ListImportErrorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListImportErrorsError](src/AmazonApplicationMigrationService/Errors/ListImportErrorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListImportsResponse&gt; ListImports(ListImportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List imports.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListImports(new ListImportsOperationRequest());
    // TODO: Handle 'response' of type ListImportsResponse
}
catch (ApiException<ListImportsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListImportsOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/ListImportsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListImportsResponse](src/AmazonApplicationMigrationService/Models/ListImportsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListImportsError](src/AmazonApplicationMigrationService/Errors/ListImportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListManagedAccountsResponse&gt; ListManagedAccounts(ListManagedAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Managed Accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListManagedAccounts(new ListManagedAccountsOperationRequest());
    // TODO: Handle 'response' of type ListManagedAccountsResponse
}
catch (ApiException<ListManagedAccountsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListManagedAccountsOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/ListManagedAccountsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListManagedAccountsResponse](src/AmazonApplicationMigrationService/Models/ListManagedAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListManagedAccountsError](src/AmazonApplicationMigrationService/Errors/ListManagedAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; PauseReplication(PauseReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Pause Replication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PauseReplication(new PauseReplicationOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<PauseReplicationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PauseReplicationOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/PauseReplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[PauseReplicationError](src/AmazonApplicationMigrationService/Errors/PauseReplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServerActionDocument&gt; PutSourceServerAction(PutSourceServerActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Put source server post migration custom action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutSourceServerAction(new PutSourceServerActionOperationRequest());
    // TODO: Handle 'response' of type SourceServerActionDocument
}
catch (ApiException<PutSourceServerActionError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutSourceServerActionOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/PutSourceServerActionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServerActionDocument](src/AmazonApplicationMigrationService/Models/SourceServerActionDocument.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[PutSourceServerActionError](src/AmazonApplicationMigrationService/Errors/PutSourceServerActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TemplateActionDocument&gt; PutTemplateAction(PutTemplateActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Put template post migration custom action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutTemplateAction(new PutTemplateActionOperationRequest());
    // TODO: Handle 'response' of type TemplateActionDocument
}
catch (ApiException<PutTemplateActionError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutTemplateActionOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/PutTemplateActionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TemplateActionDocument](src/AmazonApplicationMigrationService/Models/TemplateActionDocument.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[PutTemplateActionError](src/AmazonApplicationMigrationService/Errors/PutTemplateActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveSourceServerAction(RemoveSourceServerActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove source server post migration custom action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RemoveSourceServerAction(new RemoveSourceServerActionOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveSourceServerActionError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveSourceServerActionOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/RemoveSourceServerActionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[RemoveSourceServerActionError](src/AmazonApplicationMigrationService/Errors/RemoveSourceServerActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveTemplateAction(RemoveTemplateActionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove template post migration custom action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RemoveTemplateAction(new RemoveTemplateActionOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveTemplateActionError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTemplateActionOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/RemoveTemplateActionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[RemoveTemplateActionError](src/AmazonApplicationMigrationService/Errors/RemoveTemplateActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; ResumeReplication(ResumeReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resume Replication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ResumeReplication(new ResumeReplicationOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<ResumeReplicationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResumeReplicationOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/ResumeReplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ResumeReplicationError](src/AmazonApplicationMigrationService/Errors/ResumeReplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartExportResponse&gt; StartExport(StartExportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start export.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartExport(new StartExportOperationRequest());
    // TODO: Handle 'response' of type StartExportResponse
}
catch (ApiException<StartExportError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartExportOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/StartExportOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartExportResponse](src/AmazonApplicationMigrationService/Models/StartExportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartExportError](src/AmazonApplicationMigrationService/Errors/StartExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartImportResponse&gt; StartImport(StartImportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start import.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartImport(new StartImportOperationRequest());
    // TODO: Handle 'response' of type StartImportResponse
}
catch (ApiException<StartImportError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartImportOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/StartImportOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartImportResponse](src/AmazonApplicationMigrationService/Models/StartImportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartImportError](src/AmazonApplicationMigrationService/Errors/StartImportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; StartReplication(StartReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start replication for source server irrespective of its replication type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartReplication(new StartReplicationOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<StartReplicationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReplicationOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/StartReplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StartReplicationError](src/AmazonApplicationMigrationService/Errors/StartReplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; StopReplication(StopReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stop Replication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopReplication(new StopReplicationOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<StopReplicationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopReplicationOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/StopReplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[StopReplicationError](src/AmazonApplicationMigrationService/Errors/StopReplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Wave&gt; UnarchiveWave(UnarchiveWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unarchive wave.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UnarchiveWave(new UnarchiveWaveOperationRequest());
    // TODO: Handle 'response' of type Wave
}
catch (ApiException<UnarchiveWaveError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnarchiveWaveOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/UnarchiveWaveOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Wave](src/AmazonApplicationMigrationService/Models/Wave.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UnarchiveWaveError](src/AmazonApplicationMigrationService/Errors/UnarchiveWaveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Connector&gt; UpdateConnector(UpdateConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateConnector(new UpdateConnectorOperationRequest());
    // TODO: Handle 'response' of type Connector
}
catch (ApiException<UpdateConnectorError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectorOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/UpdateConnectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Connector](src/AmazonApplicationMigrationService/Models/Connector.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectorError](src/AmazonApplicationMigrationService/Errors/UpdateConnectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; UpdateSourceServer(UpdateSourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Source Server.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateSourceServer(new UpdateSourceServerOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<UpdateSourceServerError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSourceServerOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/UpdateSourceServerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateSourceServerError](src/AmazonApplicationMigrationService/Errors/UpdateSourceServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; UpdateSourceServerReplicationType(UpdateSourceServerReplicationTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows you to change between the AGENT_BASED replication type and the SNAPSHOT_SHIPPING replication type. SNAPSHOT_SHIPPING should be used for agentless replication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateSourceServerReplicationType(
        new UpdateSourceServerReplicationTypeOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<UpdateSourceServerReplicationTypeError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSourceServerReplicationTypeOperationRequest](src/AmazonApplicationMigrationService/Requests/Operations/UpdateSourceServerReplicationTypeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateSourceServerReplicationTypeError](src/AmazonApplicationMigrationService/Errors/UpdateSourceServerReplicationTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Replication

> Source: [Replication](src/AmazonApplicationMigrationService/Api/Replication.cs)

<details>
<summary><code>Task&lt;ReplicationConfigurationTemplate&gt; CreateReplicationConfigurationTemplate(CreateReplicationConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new ReplicationConfigurationTemplate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.CreateReplicationConfigurationTemplate(
        new CreateReplicationConfigurationTemplateOperationRequest());
    // TODO: Handle 'response' of type ReplicationConfigurationTemplate
}
catch (ApiException<CreateReplicationConfigurationTemplateError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicationConfigurationTemplateOperationRequest](src/AmazonApplicationMigrationService/Requests/Replication/CreateReplicationConfigurationTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReplicationConfigurationTemplate](src/AmazonApplicationMigrationService/Models/ReplicationConfigurationTemplate.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[CreateReplicationConfigurationTemplateError](src/AmazonApplicationMigrationService/Errors/CreateReplicationConfigurationTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteReplicationConfigurationTemplate(DeleteReplicationConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a single Replication Configuration Template by ID

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.DeleteReplicationConfigurationTemplate(
        new DeleteReplicationConfigurationTemplateOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteReplicationConfigurationTemplateError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationConfigurationTemplateOperationRequest](src/AmazonApplicationMigrationService/Requests/Replication/DeleteReplicationConfigurationTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationConfigurationTemplateError](src/AmazonApplicationMigrationService/Errors/DeleteReplicationConfigurationTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeReplicationConfigurationTemplatesResponse&gt; DescribeReplicationConfigurationTemplates(DescribeReplicationConfigurationTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all ReplicationConfigurationTemplates, filtered by replication configuration template IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.DescribeReplicationConfigurationTemplates(
        new DescribeReplicationConfigurationTemplatesOperationRequest());
    // TODO: Handle 'response' of type DescribeReplicationConfigurationTemplatesResponse
}
catch (ApiException<DescribeReplicationConfigurationTemplatesError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationConfigurationTemplatesOperationRequest](src/AmazonApplicationMigrationService/Requests/Replication/DescribeReplicationConfigurationTemplatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeReplicationConfigurationTemplatesResponse](src/AmazonApplicationMigrationService/Models/DescribeReplicationConfigurationTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationConfigurationTemplatesError](src/AmazonApplicationMigrationService/Errors/DescribeReplicationConfigurationTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReplicationConfiguration&gt; GetReplicationConfiguration(GetReplicationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all ReplicationConfigurations, filtered by Source Server ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.GetReplicationConfiguration(
        new GetReplicationConfigurationOperationRequest());
    // TODO: Handle 'response' of type ReplicationConfiguration
}
catch (ApiException<GetReplicationConfigurationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReplicationConfigurationOperationRequest](src/AmazonApplicationMigrationService/Requests/Replication/GetReplicationConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReplicationConfiguration](src/AmazonApplicationMigrationService/Models/ReplicationConfiguration.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[GetReplicationConfigurationError](src/AmazonApplicationMigrationService/Errors/GetReplicationConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; RetryDataReplication(RetryDataReplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Causes the data replication initiation sequence to begin immediately upon next Handshake for specified SourceServer IDs, regardless of when the previous initiation started. This command will not work if the SourceServer is not stalled or is in a DISCONNECTED or STOPPED state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.RetryDataReplication(new RetryDataReplicationOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<RetryDataReplicationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetryDataReplicationOperationRequest](src/AmazonApplicationMigrationService/Requests/Replication/RetryDataReplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[RetryDataReplicationError](src/AmazonApplicationMigrationService/Errors/RetryDataReplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReplicationConfiguration&gt; UpdateReplicationConfiguration(UpdateReplicationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows you to update multiple ReplicationConfigurations by Source Server ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.UpdateReplicationConfiguration(
        new UpdateReplicationConfigurationOperationRequest());
    // TODO: Handle 'response' of type ReplicationConfiguration
}
catch (ApiException<UpdateReplicationConfigurationError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateReplicationConfigurationOperationRequest](src/AmazonApplicationMigrationService/Requests/Replication/UpdateReplicationConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReplicationConfiguration](src/AmazonApplicationMigrationService/Models/ReplicationConfiguration.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateReplicationConfigurationError](src/AmazonApplicationMigrationService/Errors/UpdateReplicationConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReplicationConfigurationTemplate&gt; UpdateReplicationConfigurationTemplate(UpdateReplicationConfigurationTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a ReplicationConfigurationTemplate by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.UpdateReplicationConfigurationTemplate(
        new UpdateReplicationConfigurationTemplateOperationRequest());
    // TODO: Handle 'response' of type ReplicationConfigurationTemplate
}
catch (ApiException<UpdateReplicationConfigurationTemplateError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateReplicationConfigurationTemplateOperationRequest](src/AmazonApplicationMigrationService/Requests/Replication/UpdateReplicationConfigurationTemplateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReplicationConfigurationTemplate](src/AmazonApplicationMigrationService/Models/ReplicationConfigurationTemplate.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateReplicationConfigurationTemplateError](src/AmazonApplicationMigrationService/Errors/UpdateReplicationConfigurationTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SourceServers

> Source: [SourceServers](src/AmazonApplicationMigrationService/Api/SourceServers.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSourceServer(DeleteSourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a single source server by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceServers.DeleteSourceServer(new DeleteSourceServerOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSourceServerError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSourceServerOperationRequest](src/AmazonApplicationMigrationService/Requests/SourceServers/DeleteSourceServerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DeleteSourceServerError](src/AmazonApplicationMigrationService/Errors/DeleteSourceServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeSourceServersResponse&gt; DescribeSourceServers(DescribeSourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all SourceServers or multiple SourceServers by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceServers.DescribeSourceServers(new DescribeSourceServersOperationRequest());
    // TODO: Handle 'response' of type DescribeSourceServersResponse
}
catch (ApiException<DescribeSourceServersError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSourceServersOperationRequest](src/AmazonApplicationMigrationService/Requests/SourceServers/DescribeSourceServersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeSourceServersResponse](src/AmazonApplicationMigrationService/Models/DescribeSourceServersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DescribeSourceServersError](src/AmazonApplicationMigrationService/Errors/DescribeSourceServersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; DisconnectFromService(DisconnectFromServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disconnects specific Source Servers from Application Migration Service. Data replication is stopped immediately. All AWS resources created by Application Migration Service for enabling the replication of these source servers will be terminated / deleted within 90 minutes. Launched Test or Cutover instances will NOT be terminated. If the agent on the source server has not been prevented from communicating with Application Migration Service, then it will receive a command to uninstall itself (within approximately 10 minutes). The following properties of the SourceServer will be changed immediately: dataReplicationInfo.dataReplicationState will be set to DISCONNECTED; The totalStorageBytes property for each of dataReplicationInfo.replicatedDisks will be set to zero; dataReplicationInfo.lagDuration and dataReplicationInfo.etaDateTime will be nullified.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceServers.DisconnectFromService(new DisconnectFromServiceOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<DisconnectFromServiceError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisconnectFromServiceOperationRequest](src/AmazonApplicationMigrationService/Requests/SourceServers/DisconnectFromServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DisconnectFromServiceError](src/AmazonApplicationMigrationService/Errors/DisconnectFromServiceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; InitializeService(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initialize Application Migration Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceServers.InitializeService();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<InitializeServiceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[InitializeServiceError](src/AmazonApplicationMigrationService/Errors/InitializeServiceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SourceServer&gt; MarkAsArchived(MarkAsArchivedOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Archives specific Source Servers by setting the SourceServer.isArchived property to true for specified SourceServers by ID. This command only works for SourceServers with a lifecycle state that equals DISCONNECTED or CUTOVER.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SourceServers.MarkAsArchived(new MarkAsArchivedOperationRequest());
    // TODO: Handle 'response' of type SourceServer
}
catch (ApiException<MarkAsArchivedError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MarkAsArchivedOperationRequest](src/AmazonApplicationMigrationService/Requests/SourceServers/MarkAsArchivedOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SourceServer](src/AmazonApplicationMigrationService/Models/SourceServer.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[MarkAsArchivedError](src/AmazonApplicationMigrationService/Errors/MarkAsArchivedError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonApplicationMigrationService/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all tags for your Application Migration Service resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonApplicationMigrationService/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonApplicationMigrationService/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonApplicationMigrationService/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or overwrites only the specified tags for the specified Application Migration Service resource or resources. When you specify an existing tag key, the value is overwritten with the new value. Each resource can have a maximum of 50 tags. Each tag consists of a key and optional value.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonApplicationMigrationService/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonApplicationMigrationService/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified set of tags from the specified set of Application Migration Service resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonApplicationMigrationService/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonApplicationMigrationService/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## VcenterClients

> Source: [VcenterClients](src/AmazonApplicationMigrationService/Api/VcenterClients.cs)

<details>
<summary><code>Task&lt;DescribeVcenterClientsResponse&gt; DescribeVcenterClients(DescribeVcenterClientsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the installed vCenter clients.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VcenterClients.DescribeVcenterClients(new DescribeVcenterClientsRequest());
    // TODO: Handle 'response' of type DescribeVcenterClientsResponse
}
catch (ApiException<DescribeVcenterClientsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeVcenterClientsRequest](src/AmazonApplicationMigrationService/Requests/VcenterClients/DescribeVcenterClientsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeVcenterClientsResponse](src/AmazonApplicationMigrationService/Models/DescribeVcenterClientsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DescribeVcenterClientsError](src/AmazonApplicationMigrationService/Errors/DescribeVcenterClientsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Waves

> Source: [Waves](src/AmazonApplicationMigrationService/Api/Waves.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateApplications(AssociateApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate applications to wave.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Waves.AssociateApplications(new AssociateApplicationsOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateApplicationsError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateApplicationsOperationRequest](src/AmazonApplicationMigrationService/Requests/Waves/AssociateApplicationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[AssociateApplicationsError](src/AmazonApplicationMigrationService/Errors/AssociateApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Wave&gt; CreateWave(CreateWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create wave.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Waves.CreateWave(new CreateWaveOperationRequest());
    // TODO: Handle 'response' of type Wave
}
catch (ApiException<CreateWaveError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWaveOperationRequest](src/AmazonApplicationMigrationService/Requests/Waves/CreateWaveOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Wave](src/AmazonApplicationMigrationService/Models/Wave.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[CreateWaveError](src/AmazonApplicationMigrationService/Errors/CreateWaveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteWave(DeleteWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete wave.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Waves.DeleteWave(new DeleteWaveOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteWaveError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWaveOperationRequest](src/AmazonApplicationMigrationService/Requests/Waves/DeleteWaveOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[DeleteWaveError](src/AmazonApplicationMigrationService/Errors/DeleteWaveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWavesResponse&gt; ListWaves(ListWavesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all waves or multiple waves by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Waves.ListWaves(new ListWavesOperationRequest());
    // TODO: Handle 'response' of type ListWavesResponse
}
catch (ApiException<ListWavesError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWavesOperationRequest](src/AmazonApplicationMigrationService/Requests/Waves/ListWavesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWavesResponse](src/AmazonApplicationMigrationService/Models/ListWavesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[ListWavesError](src/AmazonApplicationMigrationService/Errors/ListWavesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Wave&gt; UpdateWave(UpdateWaveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update wave.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Waves.UpdateWave(new UpdateWaveOperationRequest());
    // TODO: Handle 'response' of type Wave
}
catch (ApiException<UpdateWaveError> ex)
{
    if (ex.Error.TryGetUninitializedAccountException(out var error))
    {
        // TODO: Handle 'error' of type UninitializedAccountException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWaveOperationRequest](src/AmazonApplicationMigrationService/Requests/Waves/UpdateWaveOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Wave](src/AmazonApplicationMigrationService/Models/Wave.cs)</code>

**OnError**: <code>[ApiException](src/AmazonApplicationMigrationService/Core/Exceptions/ApiException.cs)&lt;[UpdateWaveError](src/AmazonApplicationMigrationService/Errors/UpdateWaveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

