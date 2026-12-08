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
using AmazonBedrock.Requests.MarketplaceModel;

namespace AmazonBedrock.Api;

public sealed class MarketplaceModel
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MarketplaceModel(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Marketplace Model Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateMarketplaceModelEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMarketplaceModelEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an endpoint for a model from Amazon Bedrock Marketplace. The endpoint is hosted by Amazon SageMaker.
    /// </remarks>
    public Task<CreateMarketplaceModelEndpointResponse> CreateMarketplaceModelEndpoint(CreateMarketplaceModelEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/marketplace-model/endpoints"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMarketplaceModelEndpointResponse>(),
            CreateMarketplaceModelEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Marketplace Model Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMarketplaceModelEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an endpoint for a model from Amazon Bedrock Marketplace.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteMarketplaceModelEndpoint(DeleteMarketplaceModelEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/marketplace-model/endpoints/{endpointArn}"),
            [new TemplateParam("endpointArn", request.EndpointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteMarketplaceModelEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Marketplace Model Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMarketplaceModelEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMarketplaceModelEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves details about a specific endpoint for a model from Amazon Bedrock Marketplace.
    /// </remarks>
    public Task<GetMarketplaceModelEndpointResponse> GetMarketplaceModelEndpoint(GetMarketplaceModelEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/marketplace-model/endpoints/{endpointArn}"),
            [new TemplateParam("endpointArn", request.EndpointArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMarketplaceModelEndpointResponse>(),
            GetMarketplaceModelEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Marketplace Model Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMarketplaceModelEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMarketplaceModelEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the endpoints for models from Amazon Bedrock Marketplace in your Amazon Web Services account.
    /// </remarks>
    public Task<ListMarketplaceModelEndpointsResponse> ListMarketplaceModelEndpoints(ListMarketplaceModelEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/marketplace-model/endpoints"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("modelSourceIdentifier", request.ModelSourceIdentifier),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMarketplaceModelEndpointsResponse>(),
            ListMarketplaceModelEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Marketplace Model Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateMarketplaceModelEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMarketplaceModelEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of an existing endpoint for a model from Amazon Bedrock Marketplace.
    /// </remarks>
    public Task<UpdateMarketplaceModelEndpointResponse> UpdateMarketplaceModelEndpoint(UpdateMarketplaceModelEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/marketplace-model/endpoints/{endpointArn}"),
            [new TemplateParam("endpointArn", request.EndpointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateMarketplaceModelEndpointResponse>(),
            UpdateMarketplaceModelEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
