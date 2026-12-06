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
using AmazonApplicationMigrationService.Requests.Replication;

namespace AmazonApplicationMigrationService.Api;

public sealed class Replication
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Replication(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Replication Configuration Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReplicationConfigurationTemplate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReplicationConfigurationTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new ReplicationConfigurationTemplate.
    /// </remarks>
    public Task<ReplicationConfigurationTemplate> CreateReplicationConfigurationTemplate(CreateReplicationConfigurationTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/CreateReplicationConfigurationTemplate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReplicationConfigurationTemplate>(),
            CreateReplicationConfigurationTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Replication Configuration Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteReplicationConfigurationTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a single Replication Configuration Template by ID
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteReplicationConfigurationTemplate(DeleteReplicationConfigurationTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/DeleteReplicationConfigurationTemplate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteReplicationConfigurationTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Replication Configuration Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeReplicationConfigurationTemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeReplicationConfigurationTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all ReplicationConfigurationTemplates, filtered by replication configuration template IDs.
    /// </remarks>
    public Task<DescribeReplicationConfigurationTemplatesResponse> DescribeReplicationConfigurationTemplates(DescribeReplicationConfigurationTemplatesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/DescribeReplicationConfigurationTemplates"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeReplicationConfigurationTemplatesResponse>(),
            DescribeReplicationConfigurationTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Replication Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReplicationConfiguration"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReplicationConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all ReplicationConfigurations, filtered by Source Server ID.
    /// </remarks>
    public Task<ReplicationConfiguration> GetReplicationConfiguration(GetReplicationConfigurationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/GetReplicationConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReplicationConfiguration>(),
            GetReplicationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retry Data Replication
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SourceServer"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetryDataReplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Causes the data replication initiation sequence to begin immediately upon next Handshake for specified SourceServer IDs, regardless of when the previous initiation started. This command will not work if the SourceServer is not stalled or is in a DISCONNECTED or STOPPED state.
    /// </remarks>
    public Task<SourceServer> RetryDataReplication(RetryDataReplicationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/RetryDataReplication"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SourceServer>(),
            RetryDataReplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Replication Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReplicationConfiguration"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateReplicationConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows you to update multiple ReplicationConfigurations by Source Server ID.
    /// </remarks>
    public Task<ReplicationConfiguration> UpdateReplicationConfiguration(UpdateReplicationConfigurationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/UpdateReplicationConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReplicationConfiguration>(),
            UpdateReplicationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Replication Configuration Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReplicationConfigurationTemplate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateReplicationConfigurationTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a ReplicationConfigurationTemplate by ID.
    /// </remarks>
    public Task<ReplicationConfigurationTemplate> UpdateReplicationConfigurationTemplate(UpdateReplicationConfigurationTemplateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/UpdateReplicationConfigurationTemplate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReplicationConfigurationTemplate>(),
            UpdateReplicationConfigurationTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
