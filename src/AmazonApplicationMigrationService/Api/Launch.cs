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
using AmazonApplicationMigrationService.Requests.Launch;

namespace AmazonApplicationMigrationService.Api;

public sealed class Launch
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Launch(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Launch Configuration Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LaunchConfigurationTemplate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateLaunchConfigurationTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new Launch Configuration Template.
    /// </remarks>
    public Task<LaunchConfigurationTemplate> CreateLaunchConfigurationTemplate(CreateLaunchConfigurationTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/CreateLaunchConfigurationTemplate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<LaunchConfigurationTemplate>(),
            CreateLaunchConfigurationTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Launch Configuration Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="LaunchConfigurationTemplate"/> of <see cref="CreateLaunchConfigurationTemplateError"/> instance.</returns>
    /// <remarks>
    /// Creates a new Launch Configuration Template.
    /// </remarks>
    public Task<ApiResult<LaunchConfigurationTemplate, CreateLaunchConfigurationTemplateError>> CreateLaunchConfigurationTemplateAsResult(CreateLaunchConfigurationTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/CreateLaunchConfigurationTemplate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<LaunchConfigurationTemplate>(),
            CreateLaunchConfigurationTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Launch Configuration Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteLaunchConfigurationTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a single Launch Configuration Template by ID.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteLaunchConfigurationTemplate(DeleteLaunchConfigurationTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/DeleteLaunchConfigurationTemplate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteLaunchConfigurationTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Launch Configuration Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteLaunchConfigurationTemplateError"/> instance.</returns>
    /// <remarks>
    /// Deletes a single Launch Configuration Template by ID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLaunchConfigurationTemplateError>> DeleteLaunchConfigurationTemplateAsResult(DeleteLaunchConfigurationTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/DeleteLaunchConfigurationTemplate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteLaunchConfigurationTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Launch Configuration Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeLaunchConfigurationTemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeLaunchConfigurationTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all Launch Configuration Templates, filtered by Launch Configuration Template IDs
    /// </remarks>
    public Task<DescribeLaunchConfigurationTemplatesResponse> DescribeLaunchConfigurationTemplates(DescribeLaunchConfigurationTemplatesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/DescribeLaunchConfigurationTemplates"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeLaunchConfigurationTemplatesResponse>(),
            DescribeLaunchConfigurationTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Launch Configuration Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeLaunchConfigurationTemplatesResponse"/> of <see cref="DescribeLaunchConfigurationTemplatesError"/> instance.</returns>
    /// <remarks>
    /// Lists all Launch Configuration Templates, filtered by Launch Configuration Template IDs
    /// </remarks>
    public Task<ApiResult<DescribeLaunchConfigurationTemplatesResponse, DescribeLaunchConfigurationTemplatesError>> DescribeLaunchConfigurationTemplatesAsResult(DescribeLaunchConfigurationTemplatesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/DescribeLaunchConfigurationTemplates"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeLaunchConfigurationTemplatesResponse>(),
            DescribeLaunchConfigurationTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Launch Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LaunchConfiguration"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLaunchConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all LaunchConfigurations available, filtered by Source Server IDs.
    /// </remarks>
    public Task<LaunchConfiguration> GetLaunchConfiguration(GetLaunchConfigurationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/GetLaunchConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<LaunchConfiguration>(),
            GetLaunchConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Launch Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="LaunchConfiguration"/> of <see cref="GetLaunchConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Lists all LaunchConfigurations available, filtered by Source Server IDs.
    /// </remarks>
    public Task<ApiResult<LaunchConfiguration, GetLaunchConfigurationError>> GetLaunchConfigurationAsResult(GetLaunchConfigurationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/GetLaunchConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<LaunchConfiguration>(),
            GetLaunchConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Launch Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LaunchConfiguration"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateLaunchConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates multiple LaunchConfigurations by Source Server ID. bootMode valid values are LEGACY_BIOS | UEFI | USE_SOURCE
    /// </remarks>
    public Task<LaunchConfiguration> UpdateLaunchConfiguration(UpdateLaunchConfigurationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/UpdateLaunchConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<LaunchConfiguration>(),
            UpdateLaunchConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Launch Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="LaunchConfiguration"/> of <see cref="UpdateLaunchConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates multiple LaunchConfigurations by Source Server ID. bootMode valid values are LEGACY_BIOS | UEFI | USE_SOURCE
    /// </remarks>
    public Task<ApiResult<LaunchConfiguration, UpdateLaunchConfigurationError>> UpdateLaunchConfigurationAsResult(UpdateLaunchConfigurationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/UpdateLaunchConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<LaunchConfiguration>(),
            UpdateLaunchConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Launch Configuration Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LaunchConfigurationTemplate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateLaunchConfigurationTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing Launch Configuration Template by ID.
    /// </remarks>
    public Task<LaunchConfigurationTemplate> UpdateLaunchConfigurationTemplate(UpdateLaunchConfigurationTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/UpdateLaunchConfigurationTemplate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<LaunchConfigurationTemplate>(),
            UpdateLaunchConfigurationTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Launch Configuration Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="LaunchConfigurationTemplate"/> of <see cref="UpdateLaunchConfigurationTemplateError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing Launch Configuration Template by ID.
    /// </remarks>
    public Task<ApiResult<LaunchConfigurationTemplate, UpdateLaunchConfigurationTemplateError>> UpdateLaunchConfigurationTemplateAsResult(UpdateLaunchConfigurationTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/UpdateLaunchConfigurationTemplate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<LaunchConfigurationTemplate>(),
            UpdateLaunchConfigurationTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
