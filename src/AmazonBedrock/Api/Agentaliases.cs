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
using AmazonBedrock.Requests.Agentaliases;

namespace AmazonBedrock.Api;

public sealed class Agentaliases
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Agentaliases(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Agent Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAgentAliasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAgentAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an alias of an agent that can be used to deploy the agent.
    /// </remarks>
    public Task<CreateAgentAliasResponse> CreateAgentAlias(CreateAgentAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/agentaliases/"),
            [new TemplateParam("agentId", request.AgentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAgentAliasResponse>(),
            CreateAgentAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Agent Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAgentAliasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAgentAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an alias of an agent.
    /// </remarks>
    public Task<DeleteAgentAliasResponse> DeleteAgentAlias(DeleteAgentAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/agentaliases/{agentAliasId}/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentAliasId", request.AgentAliasId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAgentAliasResponse>(),
            DeleteAgentAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentAliasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about an alias of an agent.
    /// </remarks>
    public Task<GetAgentAliasResponse> GetAgentAlias(GetAgentAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/agentaliases/{agentAliasId}/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentAliasId", request.AgentAliasId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentAliasResponse>(),
            GetAgentAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Aliases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentAliasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentAliasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the aliases of an agent and information about each one.
    /// </remarks>
    public Task<ListAgentAliasesResponse> ListAgentAliases(ListAgentAliasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/agentaliases/"),
            [new TemplateParam("agentId", request.AgentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAgentAliasesResponse>(),
            ListAgentAliasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Agent Alias
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAgentAliasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAgentAliasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates configurations for an alias of an agent.
    /// </remarks>
    public Task<UpdateAgentAliasResponse> UpdateAgentAlias(UpdateAgentAliasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/agentaliases/{agentAliasId}/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentAliasId", request.AgentAliasId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAgentAliasResponse>(),
            UpdateAgentAliasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
