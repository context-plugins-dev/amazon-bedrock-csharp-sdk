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
using AmazonBedrock.Requests.Invocations;

namespace AmazonBedrock.Api;

public sealed class Invocations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Invocations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Invocation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateInvocationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateInvocationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new invocation within a session. An invocation groups the related invocation steps that store the content from a conversation. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions. Related APIs ListInvocations ListSessions GetSession
    /// </remarks>
    public Task<CreateInvocationResponse> CreateInvocation(CreateInvocationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/sessions/{sessionIdentifier}/invocations/"),
            [new TemplateParam("sessionIdentifier", request.SessionIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateInvocationResponse>(),
            CreateInvocationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent Card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentCardResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentCardError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the A2A agent card associated with an AgentCore Runtime agent.
    /// </remarks>
    public Task<GetAgentCardResponse> GetAgentCard(GetAgentCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/runtimes/{agentRuntimeArn}/invocations/.well-known/agent-card.json"),
            [new TemplateParam("agentRuntimeArn", request.AgentRuntimeArn)],
            [new Param("qualifier", request.Qualifier)],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Runtime-Session-Id",
                    request.XAmznBedrockAgentCoreRuntimeSessionId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentCardResponse>(),
            GetAgentCardError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Agent Runtime
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeAgentRuntimeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeAgentRuntimeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends a request to an agent or tool hosted in an Amazon Bedrock AgentCore Runtime and receives responses in real-time. To invoke an agent, you can specify either the AgentCore Runtime ARN or the agent ID with an account ID, and provide a payload containing your request. When you use the agent ID instead of the full ARN, you don't need to URL-encode the identifier. You can optionally specify a qualifier to target a specific endpoint of the agent. This operation supports streaming responses, allowing you to receive partial responses as they become available. We recommend using pagination to ensure that the operation returns quickly and successfully when processing large responses. For example code, see Invoke an AgentCore Runtime agent. If you're integrating your agent with OAuth, you can't use the Amazon Web Services SDK to call InvokeAgentRuntime. Instead, make a HTTPS request to InvokeAgentRuntime. For an example, see Authenticate and authorize with Inbound Auth and Outbound Auth. To use this operation, you must have the bedrock-agentcore:InvokeAgentRuntime permission. If you are making a call to InvokeAgentRuntime on behalf of a user ID with the X-Amzn-Bedrock-AgentCore-Runtime-U
    /// </remarks>
    public Task<InvokeAgentRuntimeResponse> InvokeAgentRuntime(InvokeAgentRuntimeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/runtimes/{agentRuntimeArn}/invocations"),
            [new TemplateParam("agentRuntimeArn", request.AgentRuntimeArn)],
            [new Param("qualifier", request.Qualifier), new Param("accountId", request.AccountId)],
            [
                new HeaderParam("Accept", request.Accept),
                new HeaderParam("Mcp-Session-Id", request.McpSessionId),
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Runtime-Session-Id",
                    request.XAmznBedrockAgentCoreRuntimeSessionId),
                new HeaderParam("Mcp-Protocol-Version", request.McpProtocolVersion),
                new HeaderParam("Mcp-Method", request.McpMethod),
                new HeaderParam("Mcp-Name", request.McpName),
                new HeaderParam("X-Amzn-Bedrock-AgentCore-Runtime-User-Id", request.XAmznBedrockAgentCoreRuntimeUserId),
                new HeaderParam("X-Amzn-Trace-Id", request.XAmznTraceId),
                new HeaderParam("traceparent", request.Traceparent),
                new HeaderParam("tracestate", request.Tracestate),
                new HeaderParam("baggage", request.Baggage),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeAgentRuntimeResponse>(),
            InvokeAgentRuntimeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Invocations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInvocationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInvocationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all invocations associated with a specific session. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.
    /// </remarks>
    public Task<ListInvocationsResponse> ListInvocations(ListInvocationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/sessions/{sessionIdentifier}/invocations/"),
            [new TemplateParam("sessionIdentifier", request.SessionIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListInvocationsResponse>(),
            ListInvocationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
