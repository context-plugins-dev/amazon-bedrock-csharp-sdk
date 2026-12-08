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
using AmazonBedrock.Requests.Endpoints;

namespace AmazonBedrock.Api;

public sealed class Endpoints
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Endpoints(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Harness Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateHarnessEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateHarnessEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to create a harness endpoint.
    /// </remarks>
    public Task<CreateHarnessEndpointResponse> CreateHarnessEndpoint(CreateHarnessEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses/{harnessId}/endpoints"),
            [new TemplateParam("harnessId", request.HarnessId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateHarnessEndpointResponse>(),
            CreateHarnessEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Harness Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteHarnessEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteHarnessEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to delete a harness endpoint.
    /// </remarks>
    public Task<DeleteHarnessEndpointResponse> DeleteHarnessEndpoint(DeleteHarnessEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses/{harnessId}/endpoints/{endpointName}"),
            [
                new TemplateParam("harnessId", request.HarnessId),
                new TemplateParam("endpointName", request.EndpointName),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteHarnessEndpointResponse>(),
            DeleteHarnessEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Harness Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetHarnessEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHarnessEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to get a single harness endpoint.
    /// </remarks>
    public Task<GetHarnessEndpointResponse> GetHarnessEndpoint(GetHarnessEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses/{harnessId}/endpoints/{endpointName}"),
            [
                new TemplateParam("harnessId", request.HarnessId),
                new TemplateParam("endpointName", request.EndpointName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetHarnessEndpointResponse>(),
            GetHarnessEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Harness Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListHarnessEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListHarnessEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to list the endpoints of a harness.
    /// </remarks>
    public Task<ListHarnessEndpointsResponse> ListHarnessEndpoints(ListHarnessEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses/{harnessId}/endpoints"),
            [new TemplateParam("harnessId", request.HarnessId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListHarnessEndpointsResponse>(),
            ListHarnessEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Harness Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateHarnessEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateHarnessEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to update a harness endpoint.
    /// </remarks>
    public Task<UpdateHarnessEndpointResponse> UpdateHarnessEndpoint(UpdateHarnessEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses/{harnessId}/endpoints/{endpointName}"),
            [
                new TemplateParam("harnessId", request.HarnessId),
                new TemplateParam("endpointName", request.EndpointName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateHarnessEndpointResponse>(),
            UpdateHarnessEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
