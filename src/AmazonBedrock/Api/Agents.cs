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
using AmazonBedrock.Requests.Agents;

namespace AmazonBedrock.Api;

public sealed class Agents
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Agents(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Amazon Bedrock Agents (now Amazon Bedrock Agents Classic) is no longer open to new customers. For capabilities similar to Bedrock Agents Classic, explore Amazon Bedrock AgentCore. Existing customers can continue to use the service as normal. For more information, see Amazon Bedrock Agents Classic availability change. Creates an agent that orchestrates interactions between foundation models, data sources, software applications, user conversations, and APIs to carry out tasks to help customers. Specify the following fields for security purposes. agentResourceRoleArn – The Amazon Resource Name (ARN) of the role with permissions to invoke API operations on an agent. (Optional) customerEncryptionKeyArn – The Amazon Resource Name (ARN) of a KMS key to encrypt the creation of the agent. (Optional) idleSessionTTLinSeconds – Specify the number of seconds for which the agent should maintain session information. After this time expires, the subsequent InvokeAgent request begins a new session. To enable your agent to retain conversational context across multiple sessions, include a memoryConfiguration object. For more information, see Configure memory. To override the default prompt behavior f
    /// </remarks>
    public Task<CreateAgentResponse> CreateAgent(CreateAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAgentResponse>(),
            CreateAgentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an agent.
    /// </remarks>
    public Task<DeleteAgentResponse> DeleteAgent(DeleteAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/"),
            [new TemplateParam("agentId", request.AgentId)],
            [new Param("skipResourceInUseCheck", request.SkipResourceInUseCheck)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAgentResponse>(),
            DeleteAgentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about an agent.
    /// </remarks>
    public Task<GetAgentResponse> GetAgent(GetAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/"),
            [new TemplateParam("agentId", request.AgentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentResponse>(),
            GetAgentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Inline Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeInlineAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeInlineAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Invokes an inline Amazon Bedrock agent using the configurations you provide with the request. Specify the following fields for security purposes. (Optional) customerEncryptionKeyArn – The Amazon Resource Name (ARN) of a KMS key to encrypt the creation of the agent. (Optional) idleSessionTTLinSeconds – Specify the number of seconds for which the agent should maintain session information. After this time expires, the subsequent InvokeInlineAgent request begins a new session. To override the default prompt behavior for agent orchestration and to use advanced prompts, include a promptOverrideConfiguration object. For more information, see Advanced prompts. The agent instructions will not be honored if your agent has only one knowledge base, uses default prompts, has no action group, and user input is disabled.
    /// </remarks>
    public Task<InvokeInlineAgentResponse> InvokeInlineAgent(InvokeInlineAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/agents/{sessionId}"),
            [new TemplateParam("sessionId", request.SessionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeInlineAgentResponse>(),
            InvokeInlineAgentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the agents belonging to an account and information about each agent.
    /// </remarks>
    public Task<ListAgentsResponse> ListAgents(ListAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAgentsResponse>(),
            ListAgentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Prepare Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PrepareAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PrepareAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a DRAFT version of the agent that can be used for internal testing.
    /// </remarks>
    public Task<PrepareAgentResponse> PrepareAgent(PrepareAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/"),
            [new TemplateParam("agentId", request.AgentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<PrepareAgentResponse>(),
            PrepareAgentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of an agent.
    /// </remarks>
    public Task<UpdateAgentResponse> UpdateAgent(UpdateAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/"),
            [new TemplateParam("agentId", request.AgentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAgentResponse>(),
            UpdateAgentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
