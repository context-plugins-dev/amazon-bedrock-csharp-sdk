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
using AmazonBedrock.Requests.Executions;

namespace AmazonBedrock.Api;

public sealed class Executions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Executions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Flow Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFlowExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFlowExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves details about a specific flow execution, including its status, start and end times, and any errors that occurred during execution.
    /// </remarks>
    public Task<GetFlowExecutionResponse> GetFlowExecution(GetFlowExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/flows/{flowIdentifier}/aliases/{flowAliasIdentifier}/executions/{executionIdentifier}"),
            [
                new TemplateParam("flowIdentifier", request.FlowIdentifier),
                new TemplateParam("flowAliasIdentifier", request.FlowAliasIdentifier),
                new TemplateParam("executionIdentifier", request.ExecutionIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFlowExecutionResponse>(),
            GetFlowExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Flow Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFlowExecutionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFlowExecutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all executions of a flow. Results can be paginated and include summary information about each execution, such as status, start and end times, and the execution's Amazon Resource Name (ARN). Flow executions is in preview release for Amazon Bedrock and is subject to change.
    /// </remarks>
    public Task<ListFlowExecutionsResponse> ListFlowExecutions(ListFlowExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/flows/{flowIdentifier}/executions"),
            [new TemplateParam("flowIdentifier", request.FlowIdentifier)],
            [
                new Param("flowAliasIdentifier", request.FlowAliasIdentifier),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFlowExecutionsResponse>(),
            ListFlowExecutionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Flow Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartFlowExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartFlowExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts an execution of an Amazon Bedrock flow. Unlike flows that run until completion or time out after five minutes, flow executions let you run flows asynchronously for longer durations. Flow executions also yield control so that your application can perform other tasks. This operation returns an Amazon Resource Name (ARN) that you can use to track and manage your flow execution. Flow executions is in preview release for Amazon Bedrock and is subject to change.
    /// </remarks>
    public Task<StartFlowExecutionResponse> StartFlowExecution(StartFlowExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/flows/{flowIdentifier}/aliases/{flowAliasIdentifier}/executions"),
            [
                new TemplateParam("flowIdentifier", request.FlowIdentifier),
                new TemplateParam("flowAliasIdentifier", request.FlowAliasIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartFlowExecutionResponse>(),
            StartFlowExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
