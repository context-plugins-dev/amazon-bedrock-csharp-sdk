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
using AmazonBedrock.Requests.AbTests;

namespace AmazonBedrock.Api;

public sealed class AbTests
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AbTests(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create ABTest
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAbTestResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAbTestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an A/B test for comparing agent configurations. A/B tests split traffic between a control variant and a treatment variant through a gateway, then evaluate performance using online evaluation configurations to determine which variant performs better.
    /// </remarks>
    public Task<CreateAbTestResponse> CreateAbTest(CreateAbTestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ab-tests"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAbTestResponse>(),
            CreateAbTestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete ABTest
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAbTestResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAbTestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an A/B test and its associated gateway rules.
    /// </remarks>
    public Task<DeleteAbTestResponse> DeleteAbTest(DeleteAbTestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ab-tests/{abTestId}"),
            [new TemplateParam("abTestId", request.AbTestId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAbTestResponse>(),
            DeleteAbTestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get ABTest
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAbTestResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAbTestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about an A/B test, including its configuration, status, and statistical results.
    /// </remarks>
    public Task<GetAbTestResponse> GetAbTest(GetAbTestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ab-tests/{abTestId}"),
            [new TemplateParam("abTestId", request.AbTestId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAbTestResponse>(),
            GetAbTestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List ABTests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAbTestsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAbTestsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all A/B tests in the account.
    /// </remarks>
    public Task<ListAbTestsResponse> ListAbTests(ListAbTestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ab-tests"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAbTestsResponse>(),
            ListAbTestsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update ABTest
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAbTestResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAbTestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an A/B test's configuration, including variants, traffic allocation, evaluation settings, or execution status.
    /// </remarks>
    public Task<UpdateAbTestResponse> UpdateAbTest(UpdateAbTestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ab-tests/{abTestId}"),
            [new TemplateParam("abTestId", request.AbTestId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAbTestResponse>(),
            UpdateAbTestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
