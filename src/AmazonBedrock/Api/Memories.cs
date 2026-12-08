using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonBedrock.Core;
using AmazonBedrock.Core.Exceptions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Core.Request;
using AmazonBedrock.Core.Response;
using AmazonBedrock.Errors;
using AmazonBedrock.Models;
using AmazonBedrock.Requests.Memories;

namespace AmazonBedrock.Api;

public sealed class Memories
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Memories(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Memory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateMemoryOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMemoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new Amazon Bedrock AgentCore Memory resource.
    /// </remarks>
    public Task<CreateMemoryOutput> CreateMemory(CreateMemoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/memories/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMemoryOutput>(),
            CreateMemoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Agent Memory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAgentMemoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes memory from the specified memory identifier.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAgentMemory(DeleteAgentMemoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/agents/{agentId}/agentAliases/{agentAliasId}/memories"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentAliasId", request.AgentAliasId)],
            [new Param("memoryId", request.MemoryId), new Param("sessionId", request.SessionId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAgentMemoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent Memory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentMemoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentMemoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the sessions stored in the memory of the agent.
    /// </remarks>
    public Task<GetAgentMemoryResponse> GetAgentMemory(GetAgentMemoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/agents/{agentId}/agentAliases/{agentAliasId}/memories"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentAliasId", request.AgentAliasId)],
            [
                new Param("memoryType", request.MemoryType),
                new Param("memoryId", request.MemoryId),
                new Param("nextToken", request.NextToken),
                new Param("maxItems", request.MaxItems),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentMemoryResponse>(),
            GetAgentMemoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Memories
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMemoriesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMemoriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the available Amazon Bedrock AgentCore Memory resources in the current Amazon Web Services Region.
    /// </remarks>
    public Task<ListMemoriesOutput> ListMemories(ListMemoriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/memories/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListMemoriesOutput>(),
            ListMemoriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
