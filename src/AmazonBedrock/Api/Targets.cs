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
using AmazonBedrock.Requests.Targets;

namespace AmazonBedrock.Api;

public sealed class Targets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Targets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Gateway Target
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateGatewayTargetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateGatewayTargetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a target for a gateway. A target defines an endpoint that the gateway can connect to.
    /// </remarks>
    public Task<CreateGatewayTargetResponse> CreateGatewayTarget(CreateGatewayTargetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/targets/"),
            [new TemplateParam("gatewayIdentifier", request.GatewayIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGatewayTargetResponse>(),
            CreateGatewayTargetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Gateway Target
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteGatewayTargetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteGatewayTargetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a gateway target. You cannot delete a target that is in a pending authorization state (CREATE_PENDING_AUTH, UPDATE_PENDING_AUTH, or SYNCHRONIZE_PENDING_AUTH). Wait for the authorization to complete or fail before deleting the target.
    /// </remarks>
    public Task<DeleteGatewayTargetResponse> DeleteGatewayTarget(DeleteGatewayTargetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/targets/{targetId}/"),
            [
                new TemplateParam("gatewayIdentifier", request.GatewayIdentifier),
                new TemplateParam("targetId", request.TargetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteGatewayTargetResponse>(),
            DeleteGatewayTargetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Gateway Target
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetGatewayTargetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGatewayTargetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific gateway target.
    /// </remarks>
    public Task<GetGatewayTargetResponse> GetGatewayTarget(GetGatewayTargetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/targets/{targetId}/"),
            [
                new TemplateParam("gatewayIdentifier", request.GatewayIdentifier),
                new TemplateParam("targetId", request.TargetId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGatewayTargetResponse>(),
            GetGatewayTargetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Gateway Targets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGatewayTargetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListGatewayTargetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all targets for a specific gateway.
    /// </remarks>
    public Task<ListGatewayTargetsResponse> ListGatewayTargets(ListGatewayTargetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/targets/"),
            [new TemplateParam("gatewayIdentifier", request.GatewayIdentifier)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGatewayTargetsResponse>(),
            ListGatewayTargetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Gateway Target
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateGatewayTargetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateGatewayTargetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing gateway target. You cannot update a target that is in a pending authorization state (CREATE_PENDING_AUTH, UPDATE_PENDING_AUTH, or SYNCHRONIZE_PENDING_AUTH). Wait for the authorization to complete or fail before updating the target.
    /// </remarks>
    public Task<UpdateGatewayTargetResponse> UpdateGatewayTarget(UpdateGatewayTargetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/targets/{targetId}/"),
            [
                new TemplateParam("gatewayIdentifier", request.GatewayIdentifier),
                new TemplateParam("targetId", request.TargetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateGatewayTargetResponse>(),
            UpdateGatewayTargetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
