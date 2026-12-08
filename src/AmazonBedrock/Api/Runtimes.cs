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
using AmazonBedrock.Requests.Runtimes;

namespace AmazonBedrock.Api;

public sealed class Runtimes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Runtimes(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Agent Runtime
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAgentRuntimeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAgentRuntimeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon Bedrock AgentCore Runtime.
    /// </remarks>
    public Task<CreateAgentRuntimeResponse> CreateAgentRuntime(CreateAgentRuntimeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/runtimes/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAgentRuntimeResponse>(),
            CreateAgentRuntimeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Agent Runtime
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAgentRuntimeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAgentRuntimeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Amazon Bedrock AgentCore Runtime, or a single version of an AgentCore Runtime when you provide the version qualifier.
    /// </remarks>
    public Task<DeleteAgentRuntimeResponse> DeleteAgentRuntime(DeleteAgentRuntimeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/runtimes/{agentRuntimeId}/"),
            [new TemplateParam("agentRuntimeId", request.AgentRuntimeId)],
            [new Param("version", request.Version), new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAgentRuntimeResponse>(),
            DeleteAgentRuntimeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent Runtime
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentRuntimeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentRuntimeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an Amazon Bedrock AgentCore Runtime.
    /// </remarks>
    public Task<GetAgentRuntimeResponse> GetAgentRuntime(GetAgentRuntimeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/runtimes/{agentRuntimeId}/"),
            [new TemplateParam("agentRuntimeId", request.AgentRuntimeId)],
            [new Param("version", request.Version)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentRuntimeResponse>(),
            GetAgentRuntimeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Runtimes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentRuntimesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentRuntimesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all Amazon Secure Agents in your account.
    /// </remarks>
    public Task<ListAgentRuntimesResponse> ListAgentRuntimes(ListAgentRuntimesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/runtimes/"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListAgentRuntimesResponse>(),
            ListAgentRuntimesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Agent Runtime
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAgentRuntimeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAgentRuntimeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing Amazon Secure Agent.
    /// </remarks>
    public Task<UpdateAgentRuntimeResponse> UpdateAgentRuntime(UpdateAgentRuntimeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/runtimes/{agentRuntimeId}/"),
            [new TemplateParam("agentRuntimeId", request.AgentRuntimeId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAgentRuntimeResponse>(),
            UpdateAgentRuntimeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
