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
using AmazonBedrock.Requests.Harnesses;

namespace AmazonBedrock.Api;

public sealed class Harnesses
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Harnesses(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Harness
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateHarnessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateHarnessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to create a harness.
    /// </remarks>
    public Task<CreateHarnessResponse> CreateHarness(CreateHarnessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateHarnessResponse>(),
            CreateHarnessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Harness
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteHarnessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteHarnessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to delete a Harness.
    /// </remarks>
    public Task<DeleteHarnessResponse> DeleteHarness(DeleteHarnessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses/{harnessId}"),
            [new TemplateParam("harnessId", request.HarnessId)],
            [
                new Param("clientToken", request.ClientToken),
                new Param("deleteManagedMemory", request.DeleteManagedMemory),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteHarnessResponse>(),
            DeleteHarnessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Harness
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetHarnessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHarnessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to get a single harness.
    /// </remarks>
    public Task<GetHarnessResponse> GetHarness(GetHarnessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses/{harnessId}"),
            [new TemplateParam("harnessId", request.HarnessId)],
            [new Param("harnessVersion", request.HarnessVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetHarnessResponse>(),
            GetHarnessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Harness
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeHarnessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeHarnessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to invoke a Harness.
    /// </remarks>
    public Task<InvokeHarnessResponse> InvokeHarness(InvokeHarnessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/harnesses/invoke"),
            [],
            [new Param("harnessArn", request.HarnessArn), new Param("qualifier", request.Qualifier)],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Runtime-Session-Id",
                    request.XAmznBedrockAgentCoreRuntimeSessionId),
                new HeaderParam("X-Amzn-Bedrock-AgentCore-Runtime-User-Id", request.XAmznBedrockAgentCoreRuntimeUserId),
                new HeaderParam("traceparent", request.Traceparent),
                new HeaderParam("tracestate", request.Tracestate),
                new HeaderParam("X-Amzn-Trace-Id", request.XAmznTraceId),
                new HeaderParam("baggage", request.Baggage),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeHarnessResponse>(),
            InvokeHarnessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Harnesses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListHarnessesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListHarnessesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to list harnesses.
    /// </remarks>
    public Task<ListHarnessesResponse> ListHarnesses(ListHarnessesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListHarnessesResponse>(),
            ListHarnessesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Harness
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateHarnessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateHarnessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to update a harness.
    /// </remarks>
    public Task<UpdateHarnessResponse> UpdateHarness(UpdateHarnessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses/{harnessId}"),
            [new TemplateParam("harnessId", request.HarnessId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateHarnessResponse>(),
            UpdateHarnessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
