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
using AmazonApplicationMigrationService.Requests.VcenterClients;

namespace AmazonApplicationMigrationService.Api;

public sealed class VcenterClients
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VcenterClients(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Vcenter Clients
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeVcenterClientsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeVcenterClientsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of the installed vCenter clients.
    /// </remarks>
    public Task<DescribeVcenterClientsResponse> DescribeVcenterClients(DescribeVcenterClientsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/DescribeVcenterClients"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeVcenterClientsResponse>(),
            DescribeVcenterClientsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Vcenter Clients
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeVcenterClientsResponse"/> of <see cref="DescribeVcenterClientsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of the installed vCenter clients.
    /// </remarks>
    public Task<ApiResult<DescribeVcenterClientsResponse, DescribeVcenterClientsError>> DescribeVcenterClientsAsResult(DescribeVcenterClientsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/DescribeVcenterClients"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeVcenterClientsResponse>(),
            DescribeVcenterClientsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
