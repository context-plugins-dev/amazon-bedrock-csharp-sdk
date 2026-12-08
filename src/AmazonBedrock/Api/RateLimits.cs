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
using AmazonBedrock.Requests.RateLimits;

namespace AmazonBedrock.Api;

public sealed class RateLimits
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RateLimits(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Put Gateway Rate Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchPutGatewayRateLimitsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchPutGatewayRateLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Atomically creates or updates multiple rate limits for a gateway. The operation updates existing limits with matching keys and creates new limits for new keys. If the operation fails, the service applies no changes. Retry the request after resolving the issue.
    /// </remarks>
    public Task<BatchPutGatewayRateLimitsResponse> BatchPutGatewayRateLimits(BatchPutGatewayRateLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rate-limits/batch"),
            [new TemplateParam("gatewayIdentifier", request.GatewayIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchPutGatewayRateLimitsResponse>(),
            BatchPutGatewayRateLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Gateway Rate Limit
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateGatewayRateLimitResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateGatewayRateLimitError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a rate limit for a gateway. Rate limits define throttling rules for each dimension that control request rates, token consumption rates, and concurrent connections through the gateway.
    /// </remarks>
    public Task<CreateGatewayRateLimitResponse> CreateGatewayRateLimit(CreateGatewayRateLimitRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rate-limits"),
            [new TemplateParam("gatewayIdentifier", request.GatewayIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGatewayRateLimitResponse>(),
            CreateGatewayRateLimitError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Gateway Rate Limit
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteGatewayRateLimitResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteGatewayRateLimitError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a gateway rate limit.
    /// </remarks>
    public Task<DeleteGatewayRateLimitResponse> DeleteGatewayRateLimit(DeleteGatewayRateLimitRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rate-limits/{rateLimitId}"),
            [
                new TemplateParam("gatewayIdentifier", request.GatewayIdentifier),
                new TemplateParam("rateLimitId", request.RateLimitId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteGatewayRateLimitResponse>(),
            DeleteGatewayRateLimitError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Gateway Rate Limit
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetGatewayRateLimitResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGatewayRateLimitError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a gateway rate limit.
    /// </remarks>
    public Task<GetGatewayRateLimitResponse> GetGatewayRateLimit(GetGatewayRateLimitRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rate-limits/{rateLimitId}"),
            [
                new TemplateParam("gatewayIdentifier", request.GatewayIdentifier),
                new TemplateParam("rateLimitId", request.RateLimitId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGatewayRateLimitResponse>(),
            GetGatewayRateLimitError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Gateway Rate Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGatewayRateLimitsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListGatewayRateLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all rate limits for a gateway. Results are paginated. Use the nextToken parameter to retrieve additional results.
    /// </remarks>
    public Task<ListGatewayRateLimitsResponse> ListGatewayRateLimits(ListGatewayRateLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rate-limits"),
            [new TemplateParam("gatewayIdentifier", request.GatewayIdentifier)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGatewayRateLimitsResponse>(),
            ListGatewayRateLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Gateway Rate Limit
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateGatewayRateLimitResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateGatewayRateLimitError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the entries of a gateway rate limit. The dimension keys are immutable after creation.
    /// </remarks>
    public Task<UpdateGatewayRateLimitResponse> UpdateGatewayRateLimit(UpdateGatewayRateLimitRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rate-limits/{rateLimitId}"),
            [
                new TemplateParam("gatewayIdentifier", request.GatewayIdentifier),
                new TemplateParam("rateLimitId", request.RateLimitId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateGatewayRateLimitResponse>(),
            UpdateGatewayRateLimitError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
