using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonBedrock.Core;
using AmazonBedrock.Core.Exceptions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Core.Request;
using AmazonBedrock.Core.Response;
using AmazonBedrock.Errors;
using AmazonBedrock.Models;
using AmazonBedrock.Requests.Browsers;

namespace AmazonBedrock.Api;

public sealed class Browsers
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Browsers(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Browser
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateBrowserResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBrowserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a custom browser.
    /// </remarks>
    public Task<CreateBrowserResponse> CreateBrowser(CreateBrowserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/browsers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBrowserResponse>(),
            CreateBrowserError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Browser
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteBrowserResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteBrowserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a custom browser.
    /// </remarks>
    public Task<DeleteBrowserResponse> DeleteBrowser(DeleteBrowserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/browsers/{browserId}"),
            [new TemplateParam("browserId", request.BrowserId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteBrowserResponse>(),
            DeleteBrowserError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Browser
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetBrowserResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBrowserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a custom browser.
    /// </remarks>
    public Task<GetBrowserResponse> GetBrowser(GetBrowserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/browsers/{browserId}"),
            [new TemplateParam("browserId", request.BrowserId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBrowserResponse>(),
            GetBrowserError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Browsers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBrowsersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBrowsersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all custom browsers in your account.
    /// </remarks>
    public Task<ListBrowsersResponse> ListBrowsers(ListBrowsersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/browsers"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("type", request.Type),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListBrowsersResponse>(),
            ListBrowsersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
