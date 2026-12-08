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
using AmazonBedrock.Requests.RuntimeEndpoints;

namespace AmazonBedrock.Api;

public sealed class RuntimeEndpoints
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RuntimeEndpoints(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Agent Runtime Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAgentRuntimeEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAgentRuntimeEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an AgentCore Runtime endpoint.
    /// </remarks>
    public Task<CreateAgentRuntimeEndpointResponse> CreateAgentRuntimeEndpoint(CreateAgentRuntimeEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/runtimes/{agentRuntimeId}/runtime-endpoints/"),
            [new TemplateParam("agentRuntimeId", request.AgentRuntimeId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAgentRuntimeEndpointResponse>(),
            CreateAgentRuntimeEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Agent Runtime Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAgentRuntimeEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAgentRuntimeEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an AgentCore Runtime endpoint.
    /// </remarks>
    public Task<DeleteAgentRuntimeEndpointResponse> DeleteAgentRuntimeEndpoint(DeleteAgentRuntimeEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/runtimes/{agentRuntimeId}/runtime-endpoints/{endpointName}/"),
            [
                new TemplateParam("agentRuntimeId", request.AgentRuntimeId),
                new TemplateParam("endpointName", request.EndpointName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAgentRuntimeEndpointResponse>(),
            DeleteAgentRuntimeEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent Runtime Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentRuntimeEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentRuntimeEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about an Amazon Secure AgentEndpoint.
    /// </remarks>
    public Task<GetAgentRuntimeEndpointResponse> GetAgentRuntimeEndpoint(GetAgentRuntimeEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/runtimes/{agentRuntimeId}/runtime-endpoints/{endpointName}/"),
            [
                new TemplateParam("agentRuntimeId", request.AgentRuntimeId),
                new TemplateParam("endpointName", request.EndpointName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentRuntimeEndpointResponse>(),
            GetAgentRuntimeEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Runtime Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentRuntimeEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentRuntimeEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all endpoints for a specific Amazon Secure Agent.
    /// </remarks>
    public Task<ListAgentRuntimeEndpointsResponse> ListAgentRuntimeEndpoints(ListAgentRuntimeEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/runtimes/{agentRuntimeId}/runtime-endpoints/"),
            [new TemplateParam("agentRuntimeId", request.AgentRuntimeId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListAgentRuntimeEndpointsResponse>(),
            ListAgentRuntimeEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Agent Runtime Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAgentRuntimeEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAgentRuntimeEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing Amazon Bedrock AgentCore Runtime endpoint.
    /// </remarks>
    public Task<UpdateAgentRuntimeEndpointResponse> UpdateAgentRuntimeEndpoint(UpdateAgentRuntimeEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/runtimes/{agentRuntimeId}/runtime-endpoints/{endpointName}/"),
            [
                new TemplateParam("agentRuntimeId", request.AgentRuntimeId),
                new TemplateParam("endpointName", request.EndpointName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAgentRuntimeEndpointResponse>(),
            UpdateAgentRuntimeEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
