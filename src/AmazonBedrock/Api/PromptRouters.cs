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
using AmazonBedrock.Requests.PromptRouters;

namespace AmazonBedrock.Api;

public sealed class PromptRouters
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PromptRouters(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Prompt Router
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePromptRouterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePromptRouterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a prompt router that manages the routing of requests between multiple foundation models based on the routing criteria.
    /// </remarks>
    public Task<CreatePromptRouterResponse> CreatePromptRouter(CreatePromptRouterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/prompt-routers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePromptRouterResponse>(),
            CreatePromptRouterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Prompt Router
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePromptRouterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a specified prompt router. This action cannot be undone.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeletePromptRouter(DeletePromptRouterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/prompt-routers/{promptRouterArn}"),
            [new TemplateParam("promptRouterArn", request.PromptRouterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeletePromptRouterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Prompt Router
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPromptRouterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPromptRouterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves details about a prompt router.
    /// </remarks>
    public Task<GetPromptRouterResponse> GetPromptRouter(GetPromptRouterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/prompt-routers/{promptRouterArn}"),
            [new TemplateParam("promptRouterArn", request.PromptRouterArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPromptRouterResponse>(),
            GetPromptRouterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Prompt Routers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPromptRoutersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPromptRoutersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of prompt routers.
    /// </remarks>
    public Task<ListPromptRoutersResponse> ListPromptRouters(ListPromptRoutersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/prompt-routers"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("type", request.Type),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPromptRoutersResponse>(),
            ListPromptRoutersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
