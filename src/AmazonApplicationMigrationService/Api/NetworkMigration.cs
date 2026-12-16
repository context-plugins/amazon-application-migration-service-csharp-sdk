using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonApplicationMigrationService.Core;
using AmazonApplicationMigrationService.Core.Exceptions;
using AmazonApplicationMigrationService.Core.Models;
using AmazonApplicationMigrationService.Core.Request;
using AmazonApplicationMigrationService.Core.Response;
using AmazonApplicationMigrationService.Errors;
using AmazonApplicationMigrationService.Models;
using AmazonApplicationMigrationService.Requests.NetworkMigration;

namespace AmazonApplicationMigrationService.Api;

public sealed class NetworkMigration
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NetworkMigration(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Network Migration Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NetworkMigrationDefinition"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateNetworkMigrationDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new network migration definition that specifies the source and target network configuration for a migration.
    /// </remarks>
    public Task<NetworkMigrationDefinition> CreateNetworkMigrationDefinition(CreateNetworkMigrationDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/CreateNetworkMigrationDefinition"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<NetworkMigrationDefinition>(),
            CreateNetworkMigrationDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Network Migration Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="NetworkMigrationDefinition"/> of <see cref="CreateNetworkMigrationDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new network migration definition that specifies the source and target network configuration for a migration.
    /// </remarks>
    public Task<ApiResult<NetworkMigrationDefinition, CreateNetworkMigrationDefinitionError>> CreateNetworkMigrationDefinitionAsResult(CreateNetworkMigrationDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/CreateNetworkMigrationDefinition"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<NetworkMigrationDefinition>(),
            CreateNetworkMigrationDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Network Migration Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteNetworkMigrationDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a network migration definition. This operation removes the migration definition and all associated metadata.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteNetworkMigrationDefinition(DeleteNetworkMigrationDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/DeleteNetworkMigrationDefinition"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteNetworkMigrationDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Network Migration Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteNetworkMigrationDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a network migration definition. This operation removes the migration definition and all associated metadata.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteNetworkMigrationDefinitionError>> DeleteNetworkMigrationDefinitionAsResult(DeleteNetworkMigrationDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/DeleteNetworkMigrationDefinition"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteNetworkMigrationDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Migration Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NetworkMigrationDefinition"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNetworkMigrationDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the details of a network migration definition including source and target configurations.
    /// </remarks>
    public Task<NetworkMigrationDefinition> GetNetworkMigrationDefinition(GetNetworkMigrationDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/GetNetworkMigrationDefinition"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<NetworkMigrationDefinition>(),
            GetNetworkMigrationDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Migration Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="NetworkMigrationDefinition"/> of <see cref="GetNetworkMigrationDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the details of a network migration definition including source and target configurations.
    /// </remarks>
    public Task<ApiResult<NetworkMigrationDefinition, GetNetworkMigrationDefinitionError>> GetNetworkMigrationDefinitionAsResult(GetNetworkMigrationDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/GetNetworkMigrationDefinition"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<NetworkMigrationDefinition>(),
            GetNetworkMigrationDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Migration Mapper Segment Construct
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetNetworkMigrationMapperSegmentConstructResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNetworkMigrationMapperSegmentConstructError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about a specific construct within a mapper segment, including its properties and configuration data.
    /// </remarks>
    public Task<GetNetworkMigrationMapperSegmentConstructResponse> GetNetworkMigrationMapperSegmentConstruct(GetNetworkMigrationMapperSegmentConstructRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/GetNetworkMigrationMapperSegmentConstruct"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetNetworkMigrationMapperSegmentConstructResponse>(),
            GetNetworkMigrationMapperSegmentConstructError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Network Migration Mapper Segment Construct
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetNetworkMigrationMapperSegmentConstructResponse"/> of <see cref="GetNetworkMigrationMapperSegmentConstructError"/> instance.</returns>
    /// <remarks>
    /// Retrieves detailed information about a specific construct within a mapper segment, including its properties and configuration data.
    /// </remarks>
    public Task<ApiResult<GetNetworkMigrationMapperSegmentConstructResponse, GetNetworkMigrationMapperSegmentConstructError>> GetNetworkMigrationMapperSegmentConstructAsResult(GetNetworkMigrationMapperSegmentConstructRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/GetNetworkMigrationMapperSegmentConstruct"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetNetworkMigrationMapperSegmentConstructResponse>(),
            GetNetworkMigrationMapperSegmentConstructError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Import File Enrichments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListImportFileEnrichmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListImportFileEnrichmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists import file enrichment jobs with optional filtering by job IDs.
    /// </remarks>
    public Task<ListImportFileEnrichmentsResponse> ListImportFileEnrichments(ListImportFileEnrichmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListImportFileEnrichments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListImportFileEnrichmentsResponse>(),
            ListImportFileEnrichmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Import File Enrichments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListImportFileEnrichmentsResponse"/> of <see cref="ListImportFileEnrichmentsError"/> instance.</returns>
    /// <remarks>
    /// Lists import file enrichment jobs with optional filtering by job IDs.
    /// </remarks>
    public Task<ApiResult<ListImportFileEnrichmentsResponse, ListImportFileEnrichmentsError>> ListImportFileEnrichmentsAsResult(ListImportFileEnrichmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListImportFileEnrichments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListImportFileEnrichmentsResponse>(),
            ListImportFileEnrichmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Analyses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationAnalysesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationAnalysesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists network migration analysis jobs for a specified execution. Returns information about analysis job status and results.
    /// </remarks>
    public Task<ListNetworkMigrationAnalysesResponse> ListNetworkMigrationAnalyses(ListNetworkMigrationAnalysesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationAnalyses"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationAnalysesResponse>(),
            ListNetworkMigrationAnalysesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Analyses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationAnalysesResponse"/> of <see cref="ListNetworkMigrationAnalysesError"/> instance.</returns>
    /// <remarks>
    /// Lists network migration analysis jobs for a specified execution. Returns information about analysis job status and results.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationAnalysesResponse, ListNetworkMigrationAnalysesError>> ListNetworkMigrationAnalysesAsResult(ListNetworkMigrationAnalysesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationAnalyses"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationAnalysesResponse>(),
            ListNetworkMigrationAnalysesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Analysis Results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationAnalysisResultsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationAnalysisResultsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the results of network migration analyses, showing connectivity and compatibility findings for migrated resources.
    /// </remarks>
    public Task<ListNetworkMigrationAnalysisResultsResponse> ListNetworkMigrationAnalysisResults(ListNetworkMigrationAnalysisResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationAnalysisResults"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationAnalysisResultsResponse>(),
            ListNetworkMigrationAnalysisResultsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Analysis Results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationAnalysisResultsResponse"/> of <see cref="ListNetworkMigrationAnalysisResultsError"/> instance.</returns>
    /// <remarks>
    /// Lists the results of network migration analyses, showing connectivity and compatibility findings for migrated resources.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationAnalysisResultsResponse, ListNetworkMigrationAnalysisResultsError>> ListNetworkMigrationAnalysisResultsAsResult(ListNetworkMigrationAnalysisResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationAnalysisResults"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationAnalysisResultsResponse>(),
            ListNetworkMigrationAnalysisResultsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Code Generation Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationCodeGenerationSegmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationCodeGenerationSegmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists code generation segments, which represent individual infrastructure components generated as code templates.
    /// </remarks>
    public Task<ListNetworkMigrationCodeGenerationSegmentsResponse> ListNetworkMigrationCodeGenerationSegments(ListNetworkMigrationCodeGenerationSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationCodeGenerationSegments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationCodeGenerationSegmentsResponse>(),
            ListNetworkMigrationCodeGenerationSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Code Generation Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationCodeGenerationSegmentsResponse"/> of <see cref="ListNetworkMigrationCodeGenerationSegmentsError"/> instance.</returns>
    /// <remarks>
    /// Lists code generation segments, which represent individual infrastructure components generated as code templates.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationCodeGenerationSegmentsResponse, ListNetworkMigrationCodeGenerationSegmentsError>> ListNetworkMigrationCodeGenerationSegmentsAsResult(ListNetworkMigrationCodeGenerationSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationCodeGenerationSegments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationCodeGenerationSegmentsResponse>(),
            ListNetworkMigrationCodeGenerationSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Code Generations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationCodeGenerationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationCodeGenerationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists network migration code generation jobs, which convert network mappings into infrastructure-as-code templates.
    /// </remarks>
    public Task<ListNetworkMigrationCodeGenerationsResponse> ListNetworkMigrationCodeGenerations(ListNetworkMigrationCodeGenerationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationCodeGenerations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationCodeGenerationsResponse>(),
            ListNetworkMigrationCodeGenerationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Code Generations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationCodeGenerationsResponse"/> of <see cref="ListNetworkMigrationCodeGenerationsError"/> instance.</returns>
    /// <remarks>
    /// Lists network migration code generation jobs, which convert network mappings into infrastructure-as-code templates.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationCodeGenerationsResponse, ListNetworkMigrationCodeGenerationsError>> ListNetworkMigrationCodeGenerationsAsResult(ListNetworkMigrationCodeGenerationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationCodeGenerations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationCodeGenerationsResponse>(),
            ListNetworkMigrationCodeGenerationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationDefinitionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationDefinitionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all network migration definitions in the account, with optional filtering.
    /// </remarks>
    public Task<ListNetworkMigrationDefinitionsResponse> ListNetworkMigrationDefinitions(ListNetworkMigrationDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationDefinitions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationDefinitionsResponse>(),
            ListNetworkMigrationDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationDefinitionsResponse"/> of <see cref="ListNetworkMigrationDefinitionsError"/> instance.</returns>
    /// <remarks>
    /// Lists all network migration definitions in the account, with optional filtering.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationDefinitionsResponse, ListNetworkMigrationDefinitionsError>> ListNetworkMigrationDefinitionsAsResult(ListNetworkMigrationDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationDefinitions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationDefinitionsResponse>(),
            ListNetworkMigrationDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Deployed Stacks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationDeployedStacksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationDeployedStacksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists CloudFormation stacks that have been deployed as part of the network migration.
    /// </remarks>
    public Task<ListNetworkMigrationDeployedStacksResponse> ListNetworkMigrationDeployedStacks(ListNetworkMigrationDeployedStacksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationDeployedStacks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationDeployedStacksResponse>(),
            ListNetworkMigrationDeployedStacksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Deployed Stacks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationDeployedStacksResponse"/> of <see cref="ListNetworkMigrationDeployedStacksError"/> instance.</returns>
    /// <remarks>
    /// Lists CloudFormation stacks that have been deployed as part of the network migration.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationDeployedStacksResponse, ListNetworkMigrationDeployedStacksError>> ListNetworkMigrationDeployedStacksAsResult(ListNetworkMigrationDeployedStacksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationDeployedStacks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationDeployedStacksResponse>(),
            ListNetworkMigrationDeployedStacksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Deployments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationDeployerJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationDeploymentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists network migration deployment jobs and their current status.
    /// </remarks>
    public Task<ListNetworkMigrationDeployerJobResponse> ListNetworkMigrationDeployments(ListNetworkMigrationDeploymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationDeployments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationDeployerJobResponse>(),
            ListNetworkMigrationDeploymentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Deployments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationDeployerJobResponse"/> of <see cref="ListNetworkMigrationDeploymentsError"/> instance.</returns>
    /// <remarks>
    /// Lists network migration deployment jobs and their current status.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationDeployerJobResponse, ListNetworkMigrationDeploymentsError>> ListNetworkMigrationDeploymentsAsResult(ListNetworkMigrationDeploymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationDeployments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationDeployerJobResponse>(),
            ListNetworkMigrationDeploymentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationExecutionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationExecutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists network migration execution instances for a given definition, showing the status and progress of each execution.
    /// </remarks>
    public Task<ListNetworkMigrationExecutionsResponse> ListNetworkMigrationExecutions(ListNetworkMigrationExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationExecutions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationExecutionsResponse>(),
            ListNetworkMigrationExecutionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationExecutionsResponse"/> of <see cref="ListNetworkMigrationExecutionsError"/> instance.</returns>
    /// <remarks>
    /// Lists network migration execution instances for a given definition, showing the status and progress of each execution.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationExecutionsResponse, ListNetworkMigrationExecutionsError>> ListNetworkMigrationExecutionsAsResult(ListNetworkMigrationExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationExecutions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationExecutionsResponse>(),
            ListNetworkMigrationExecutionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Mapper Segment Constructs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationMapperSegmentConstructsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationMapperSegmentConstructsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists constructs within a mapper segment, representing individual infrastructure components like VPCs, subnets, or security groups.
    /// </remarks>
    public Task<ListNetworkMigrationMapperSegmentConstructsResponse> ListNetworkMigrationMapperSegmentConstructs(ListNetworkMigrationMapperSegmentConstructsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationMapperSegmentConstructs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationMapperSegmentConstructsResponse>(),
            ListNetworkMigrationMapperSegmentConstructsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Mapper Segment Constructs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationMapperSegmentConstructsResponse"/> of <see cref="ListNetworkMigrationMapperSegmentConstructsError"/> instance.</returns>
    /// <remarks>
    /// Lists constructs within a mapper segment, representing individual infrastructure components like VPCs, subnets, or security groups.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationMapperSegmentConstructsResponse, ListNetworkMigrationMapperSegmentConstructsError>> ListNetworkMigrationMapperSegmentConstructsAsResult(ListNetworkMigrationMapperSegmentConstructsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationMapperSegmentConstructs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationMapperSegmentConstructsResponse>(),
            ListNetworkMigrationMapperSegmentConstructsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Mapper Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationMapperSegmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationMapperSegmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists mapper segments, which represent logical groupings of network resources to be migrated together.
    /// </remarks>
    public Task<ListNetworkMigrationMapperSegmentsResponse> ListNetworkMigrationMapperSegments(ListNetworkMigrationMapperSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationMapperSegments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationMapperSegmentsResponse>(),
            ListNetworkMigrationMapperSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Mapper Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationMapperSegmentsResponse"/> of <see cref="ListNetworkMigrationMapperSegmentsError"/> instance.</returns>
    /// <remarks>
    /// Lists mapper segments, which represent logical groupings of network resources to be migrated together.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationMapperSegmentsResponse, ListNetworkMigrationMapperSegmentsError>> ListNetworkMigrationMapperSegmentsAsResult(ListNetworkMigrationMapperSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationMapperSegments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationMapperSegmentsResponse>(),
            ListNetworkMigrationMapperSegmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Mapping Updates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationMappingUpdatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationMappingUpdatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists mapping update jobs, which apply customer modifications to the generated network mappings.
    /// </remarks>
    public Task<ListNetworkMigrationMappingUpdatesResponse> ListNetworkMigrationMappingUpdates(ListNetworkMigrationMappingUpdatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationMappingUpdates"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationMappingUpdatesResponse>(),
            ListNetworkMigrationMappingUpdatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Mapping Updates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationMappingUpdatesResponse"/> of <see cref="ListNetworkMigrationMappingUpdatesError"/> instance.</returns>
    /// <remarks>
    /// Lists mapping update jobs, which apply customer modifications to the generated network mappings.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationMappingUpdatesResponse, ListNetworkMigrationMappingUpdatesError>> ListNetworkMigrationMappingUpdatesAsResult(ListNetworkMigrationMappingUpdatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationMappingUpdates"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationMappingUpdatesResponse>(),
            ListNetworkMigrationMappingUpdatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Mappings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNetworkMigrationMappingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNetworkMigrationMappingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists network migration mapping jobs, which analyze and create relationships between source and target network resources.
    /// </remarks>
    public Task<ListNetworkMigrationMappingsResponse> ListNetworkMigrationMappings(ListNetworkMigrationMappingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/ListNetworkMigrationMappings"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationMappingsResponse>(),
            ListNetworkMigrationMappingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Network Migration Mappings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNetworkMigrationMappingsResponse"/> of <see cref="ListNetworkMigrationMappingsError"/> instance.</returns>
    /// <remarks>
    /// Lists network migration mapping jobs, which analyze and create relationships between source and target network resources.
    /// </remarks>
    public Task<ApiResult<ListNetworkMigrationMappingsResponse, ListNetworkMigrationMappingsError>> ListNetworkMigrationMappingsAsResult(ListNetworkMigrationMappingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/ListNetworkMigrationMappings"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListNetworkMigrationMappingsResponse>(),
            ListNetworkMigrationMappingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Import File Enrichment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartImportFileEnrichmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartImportFileEnrichmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts an import file enrichment job to process and enrich network migration import files with additional metadata and IP assignment strategies.
    /// </remarks>
    public Task<StartImportFileEnrichmentResponse> StartImportFileEnrichment(StartImportFileEnrichmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/StartImportFileEnrichment"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartImportFileEnrichmentResponse>(),
            StartImportFileEnrichmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Import File Enrichment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartImportFileEnrichmentResponse"/> of <see cref="StartImportFileEnrichmentError"/> instance.</returns>
    /// <remarks>
    /// Starts an import file enrichment job to process and enrich network migration import files with additional metadata and IP assignment strategies.
    /// </remarks>
    public Task<ApiResult<StartImportFileEnrichmentResponse, StartImportFileEnrichmentError>> StartImportFileEnrichmentAsResult(StartImportFileEnrichmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/StartImportFileEnrichment"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartImportFileEnrichmentResponse>(),
            StartImportFileEnrichmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Network Migration Analysis
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartNetworkMigrationAnalysisResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartNetworkMigrationAnalysisError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a network migration analysis job to evaluate connectivity and compatibility of the migration mappings.
    /// </remarks>
    public Task<StartNetworkMigrationAnalysisResponse> StartNetworkMigrationAnalysis(StartNetworkMigrationAnalysisRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/StartNetworkMigrationAnalysis"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNetworkMigrationAnalysisResponse>(),
            StartNetworkMigrationAnalysisError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Network Migration Analysis
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartNetworkMigrationAnalysisResponse"/> of <see cref="StartNetworkMigrationAnalysisError"/> instance.</returns>
    /// <remarks>
    /// Starts a network migration analysis job to evaluate connectivity and compatibility of the migration mappings.
    /// </remarks>
    public Task<ApiResult<StartNetworkMigrationAnalysisResponse, StartNetworkMigrationAnalysisError>> StartNetworkMigrationAnalysisAsResult(StartNetworkMigrationAnalysisRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/StartNetworkMigrationAnalysis"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNetworkMigrationAnalysisResponse>(),
            StartNetworkMigrationAnalysisError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Network Migration Code Generation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartNetworkMigrationCodeGenerationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartNetworkMigrationCodeGenerationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a code generation job to convert network migration mappings into infrastructure-as-code templates.
    /// </remarks>
    public Task<StartNetworkMigrationCodeGenerationResponse> StartNetworkMigrationCodeGeneration(StartNetworkMigrationCodeGenerationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/StartNetworkMigrationCodeGeneration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNetworkMigrationCodeGenerationResponse>(),
            StartNetworkMigrationCodeGenerationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Network Migration Code Generation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartNetworkMigrationCodeGenerationResponse"/> of <see cref="StartNetworkMigrationCodeGenerationError"/> instance.</returns>
    /// <remarks>
    /// Starts a code generation job to convert network migration mappings into infrastructure-as-code templates.
    /// </remarks>
    public Task<ApiResult<StartNetworkMigrationCodeGenerationResponse, StartNetworkMigrationCodeGenerationError>> StartNetworkMigrationCodeGenerationAsResult(StartNetworkMigrationCodeGenerationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/StartNetworkMigrationCodeGeneration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNetworkMigrationCodeGenerationResponse>(),
            StartNetworkMigrationCodeGenerationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Network Migration Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartNetworkMigrationDeployerJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartNetworkMigrationDeploymentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a deployment job to create the target network infrastructure based on the generated code templates.
    /// </remarks>
    public Task<StartNetworkMigrationDeployerJobResponse> StartNetworkMigrationDeployment(StartNetworkMigrationDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/StartNetworkMigrationDeployment"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNetworkMigrationDeployerJobResponse>(),
            StartNetworkMigrationDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Network Migration Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartNetworkMigrationDeployerJobResponse"/> of <see cref="StartNetworkMigrationDeploymentError"/> instance.</returns>
    /// <remarks>
    /// Starts a deployment job to create the target network infrastructure based on the generated code templates.
    /// </remarks>
    public Task<ApiResult<StartNetworkMigrationDeployerJobResponse, StartNetworkMigrationDeploymentError>> StartNetworkMigrationDeploymentAsResult(StartNetworkMigrationDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/StartNetworkMigrationDeployment"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNetworkMigrationDeployerJobResponse>(),
            StartNetworkMigrationDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Network Migration Mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartNetworkMigrationMappingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartNetworkMigrationMappingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts the network migration mapping process for a given network migration execution.
    /// </remarks>
    public Task<StartNetworkMigrationMappingResponse> StartNetworkMigrationMapping(StartNetworkMigrationMappingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/StartNetworkMigrationMapping"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNetworkMigrationMappingResponse>(),
            StartNetworkMigrationMappingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Network Migration Mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartNetworkMigrationMappingResponse"/> of <see cref="StartNetworkMigrationMappingError"/> instance.</returns>
    /// <remarks>
    /// Starts the network migration mapping process for a given network migration execution.
    /// </remarks>
    public Task<ApiResult<StartNetworkMigrationMappingResponse, StartNetworkMigrationMappingError>> StartNetworkMigrationMappingAsResult(StartNetworkMigrationMappingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/StartNetworkMigrationMapping"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNetworkMigrationMappingResponse>(),
            StartNetworkMigrationMappingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Network Migration Mapping Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartNetworkMigrationMappingUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartNetworkMigrationMappingUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a job to apply customer modifications to network migration mappings, such as changing properties.
    /// </remarks>
    public Task<StartNetworkMigrationMappingUpdateResponse> StartNetworkMigrationMappingUpdate(StartNetworkMigrationMappingUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/StartNetworkMigrationMappingUpdate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNetworkMigrationMappingUpdateResponse>(),
            StartNetworkMigrationMappingUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Network Migration Mapping Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartNetworkMigrationMappingUpdateResponse"/> of <see cref="StartNetworkMigrationMappingUpdateError"/> instance.</returns>
    /// <remarks>
    /// Starts a job to apply customer modifications to network migration mappings, such as changing properties.
    /// </remarks>
    public Task<ApiResult<StartNetworkMigrationMappingUpdateResponse, StartNetworkMigrationMappingUpdateError>> StartNetworkMigrationMappingUpdateAsResult(StartNetworkMigrationMappingUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/StartNetworkMigrationMappingUpdate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartNetworkMigrationMappingUpdateResponse>(),
            StartNetworkMigrationMappingUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Network Migration Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NetworkMigrationDefinition"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateNetworkMigrationDefinitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing network migration definition with new source or target configurations.
    /// </remarks>
    public Task<NetworkMigrationDefinition> UpdateNetworkMigrationDefinition(UpdateNetworkMigrationDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/UpdateNetworkMigrationDefinition"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<NetworkMigrationDefinition>(),
            UpdateNetworkMigrationDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Network Migration Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="NetworkMigrationDefinition"/> of <see cref="UpdateNetworkMigrationDefinitionError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing network migration definition with new source or target configurations.
    /// </remarks>
    public Task<ApiResult<NetworkMigrationDefinition, UpdateNetworkMigrationDefinitionError>> UpdateNetworkMigrationDefinitionAsResult(UpdateNetworkMigrationDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/UpdateNetworkMigrationDefinition"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<NetworkMigrationDefinition>(),
            UpdateNetworkMigrationDefinitionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Network Migration Mapper Segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NetworkMigrationMapperSegment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateNetworkMigrationMapperSegmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a mapper segment's configuration, such as changing its scope tags.
    /// </remarks>
    public Task<NetworkMigrationMapperSegment> UpdateNetworkMigrationMapperSegment(UpdateNetworkMigrationMapperSegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/network-migration/UpdateNetworkMigrationMapperSegment"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<NetworkMigrationMapperSegment>(),
            UpdateNetworkMigrationMapperSegmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Network Migration Mapper Segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="NetworkMigrationMapperSegment"/> of <see cref="UpdateNetworkMigrationMapperSegmentError"/> instance.</returns>
    /// <remarks>
    /// Updates a mapper segment's configuration, such as changing its scope tags.
    /// </remarks>
    public Task<ApiResult<NetworkMigrationMapperSegment, UpdateNetworkMigrationMapperSegmentError>> UpdateNetworkMigrationMapperSegmentAsResult(UpdateNetworkMigrationMapperSegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/network-migration/UpdateNetworkMigrationMapperSegment"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<NetworkMigrationMapperSegment>(),
            UpdateNetworkMigrationMapperSegmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
