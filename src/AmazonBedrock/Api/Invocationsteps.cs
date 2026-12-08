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
using AmazonBedrock.Requests.Invocationsteps;

namespace AmazonBedrock.Api;

public sealed class Invocationsteps
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Invocationsteps(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Invocation Step
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetInvocationStepResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInvocationStepError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the details of a specific invocation step within an invocation in a session. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.
    /// </remarks>
    public Task<GetInvocationStepResponse> GetInvocationStep(GetInvocationStepRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/sessions/{sessionIdentifier}/invocationSteps/{invocationStepId}"),
            [
                new TemplateParam("invocationStepId", request.InvocationStepId),
                new TemplateParam("sessionIdentifier", request.SessionIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetInvocationStepResponse>(),
            GetInvocationStepError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Invocation Steps
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInvocationStepsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInvocationStepsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all invocation steps associated with a session and optionally, an invocation within the session. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.
    /// </remarks>
    public Task<ListInvocationStepsResponse> ListInvocationSteps(ListInvocationStepsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/sessions/{sessionIdentifier}/invocationSteps/"),
            [new TemplateParam("sessionIdentifier", request.SessionIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListInvocationStepsResponse>(),
            ListInvocationStepsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Invocation Step
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutInvocationStepResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutInvocationStepError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add an invocation step to an invocation in a session. An invocation step stores fine-grained state checkpoints, including text and images, for each interaction. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions. Related APIs: GetInvocationStep ListInvocationSteps ListInvocations ListSessions
    /// </remarks>
    public Task<PutInvocationStepResponse> PutInvocationStep(PutInvocationStepRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/sessions/{sessionIdentifier}/invocationSteps/"),
            [new TemplateParam("sessionIdentifier", request.SessionIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutInvocationStepResponse>(),
            PutInvocationStepError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
