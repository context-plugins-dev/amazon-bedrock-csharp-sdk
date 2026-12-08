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
using AmazonBedrock.Requests.Events;

namespace AmazonBedrock.Api;

public sealed class Events
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Events(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEventOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an event in an AgentCore Memory resource. Events represent interactions or activities that occur within a session and are associated with specific actors. To use this operation, you must have the bedrock-agentcore:CreateEvent permission. This operation is subject to request rate limiting.
    /// </remarks>
    public Task<CreateEventOutput> CreateEvent(CreateEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/events"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEventOutput>(),
            CreateEventError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteEventOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an event from an AgentCore Memory resource. When you delete an event, it is permanently removed. To use this operation, you must have the bedrock-agentcore:DeleteEvent permission.
    /// </remarks>
    public Task<DeleteEventOutput> DeleteEvent(DeleteEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/actor/{actorId}/sessions/{sessionId}/events/{eventId}"),
            [
                new TemplateParam("memoryId", request.MemoryId),
                new TemplateParam("sessionId", request.SessionId),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("actorId", request.ActorId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteEventOutput>(),
            DeleteEventError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEventOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific event in an AgentCore Memory resource. To use this operation, you must have the bedrock-agentcore:GetEvent permission.
    /// </remarks>
    public Task<GetEventOutput> GetEvent(GetEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/actor/{actorId}/sessions/{sessionId}/events/{eventId}"),
            [
                new TemplateParam("memoryId", request.MemoryId),
                new TemplateParam("sessionId", request.SessionId),
                new TemplateParam("actorId", request.ActorId),
                new TemplateParam("eventId", request.EventId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEventOutput>(),
            GetEventError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Flow Execution Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFlowExecutionEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFlowExecutionEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists events that occurred during a flow execution. Events provide detailed information about the execution progress, including node inputs and outputs, flow inputs and outputs, condition results, and failure events. Flow executions is in preview release for Amazon Bedrock and is subject to change.
    /// </remarks>
    public Task<ListFlowExecutionEventsResponse> ListFlowExecutionEvents(ListFlowExecutionEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary(
                "/flows/{flowIdentifier}/aliases/{flowAliasIdentifier}/executions/{executionIdentifier}/events"),
            [
                new TemplateParam("flowIdentifier", request.FlowIdentifier),
                new TemplateParam("flowAliasIdentifier", request.FlowAliasIdentifier),
                new TemplateParam("executionIdentifier", request.ExecutionIdentifier),
            ],
            [
                new Param("eventType", request.EventType),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFlowExecutionEventsResponse>(),
            ListFlowExecutionEventsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
