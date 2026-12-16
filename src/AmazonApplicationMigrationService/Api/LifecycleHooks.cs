using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonApplicationMigrationService.Core;
using AmazonApplicationMigrationService.Core.Exceptions;
using AmazonApplicationMigrationService.Core.Models;
using AmazonApplicationMigrationService.Core.Request;
using AmazonApplicationMigrationService.Core.Response;
using AmazonApplicationMigrationService.Errors;
using AmazonApplicationMigrationService.Models;
using AmazonApplicationMigrationService.Requests.LifecycleHooks;

namespace AmazonApplicationMigrationService.Api;

public sealed class LifecycleHooks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LifecycleHooks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Source Server Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSourceServerActionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSourceServerActionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List source server post migration custom actions.
    /// </remarks>
    public Task<ListSourceServerActionsResponse> ListSourceServerActions(ListSourceServerActionsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ListSourceServerActions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSourceServerActionsResponse>(),
            ListSourceServerActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Source Server Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSourceServerActionsResponse"/> of <see cref="ListSourceServerActionsError"/> instance.</returns>
    /// <remarks>
    /// List source server post migration custom actions.
    /// </remarks>
    public Task<ApiResult<ListSourceServerActionsResponse, ListSourceServerActionsError>> ListSourceServerActionsAsResult(ListSourceServerActionsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ListSourceServerActions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSourceServerActionsResponse>(),
            ListSourceServerActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Template Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTemplateActionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTemplateActionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List template post migration custom actions.
    /// </remarks>
    public Task<ListTemplateActionsResponse> ListTemplateActions(ListTemplateActionsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ListTemplateActions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListTemplateActionsResponse>(),
            ListTemplateActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Template Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListTemplateActionsResponse"/> of <see cref="ListTemplateActionsError"/> instance.</returns>
    /// <remarks>
    /// List template post migration custom actions.
    /// </remarks>
    public Task<ApiResult<ListTemplateActionsResponse, ListTemplateActionsError>> ListTemplateActionsAsResult(ListTemplateActionsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ListTemplateActions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListTemplateActionsResponse>(),
            ListTemplateActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
