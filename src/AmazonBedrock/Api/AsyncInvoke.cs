using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonBedrock.Core;
using AmazonBedrock.Core.Exceptions;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Core.Request;
using AmazonBedrock.Core.Response;
using AmazonBedrock.Errors;
using AmazonBedrock.Models;
using AmazonBedrock.Requests.AsyncInvoke;

namespace AmazonBedrock.Api;

public sealed class AsyncInvoke
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AsyncInvoke(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Async Invoke
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAsyncInvokeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAsyncInvokeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve information about an asynchronous invocation.
    /// </remarks>
    public Task<GetAsyncInvokeResponse> GetAsyncInvoke(GetAsyncInvokeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAsyncInvokeApi("/async-invoke/{invocationArn}"),
            [new TemplateParam("invocationArn", request.InvocationArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAsyncInvokeResponse>(),
            GetAsyncInvokeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Async Invokes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAsyncInvokesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAsyncInvokesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists asynchronous invocations.
    /// </remarks>
    public Task<ListAsyncInvokesResponse> ListAsyncInvokes(ListAsyncInvokesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAsyncInvokeApi("/async-invoke"),
            [],
            [
                new Param("submitTimeAfter", request.SubmitTimeAfter?.ToIso8601()),
                new Param("submitTimeBefore", request.SubmitTimeBefore?.ToIso8601()),
                new Param("statusEquals", request.StatusEquals),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAsyncInvokesResponse>(),
            ListAsyncInvokesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Async Invoke
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartAsyncInvokeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartAsyncInvokeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts an asynchronous invocation. This operation requires permission for the bedrock:InvokeModel action. To deny all inference access to resources that you specify in the modelId field, you need to deny access to the bedrock:InvokeModel and bedrock:InvokeModelWithResponseStream actions. Doing this also denies access to the resource through the Converse API actions (Converse and ConverseStream). For more information see Deny access for inference on specific models.
    /// </remarks>
    public Task<StartAsyncInvokeResponse> StartAsyncInvoke(StartAsyncInvokeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAsyncInvokeApi("/async-invoke"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartAsyncInvokeResponse>(),
            StartAsyncInvokeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
