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
using AmazonBedrock.Requests.CapacityProviders;

namespace AmazonBedrock.Api;

public sealed class CapacityProviders
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CapacityProviders(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Capacity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCapacityProviderOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCapacityProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a capacity provider. A capacity provider defines the Amazon EC2 infrastructure for AgentCore Runtime, including the operating system, allowed instance types, networking, and storage. It also specifies the IAM permissions that AgentCore uses to manage those instances. The capacity provider name must be unique within your account. After you create the capacity provider, it enters a CREATING state and transitions to READY when it is available for use.
    /// </remarks>
    public Task<CreateCapacityProviderOutput> CreateCapacityProvider(CreateCapacityProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/capacity-providers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCapacityProviderOutput>(),
            CreateCapacityProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Capacity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteCapacityProviderOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCapacityProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a capacity provider. Before you delete a capacity provider, disassociate all agent runtimes and runtime versions that reference it. If any references remain, the operation fails.
    /// </remarks>
    public Task<DeleteCapacityProviderOutput> DeleteCapacityProvider(DeleteCapacityProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/capacity-providers/{capacityProviderId}"),
            [new TemplateParam("capacityProviderId", request.CapacityProviderId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCapacityProviderOutput>(),
            DeleteCapacityProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Capacity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCapacityProviderOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCapacityProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a capacity provider, including its status, permissions configuration, and compute configuration.
    /// </remarks>
    public Task<GetCapacityProviderOutput> GetCapacityProvider(GetCapacityProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/capacity-providers/{capacityProviderId}"),
            [new TemplateParam("capacityProviderId", request.CapacityProviderId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCapacityProviderOutput>(),
            GetCapacityProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Capacity Providers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCapacityProvidersOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCapacityProvidersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the capacity providers in your account and returns summary information for each one. To retrieve the full configuration for a specific capacity provider, use GetCapacityProvider. Results are paginated; use the nextToken parameter to retrieve additional results.
    /// </remarks>
    public Task<ListCapacityProvidersOutput> ListCapacityProviders(ListCapacityProvidersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/capacity-providers"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListCapacityProvidersOutput>(),
            ListCapacityProvidersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Capacity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateCapacityProviderOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCapacityProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a capacity provider. Only the description can be changed. To change other configuration, such as instance types, networking, or storage, create a new capacity provider.
    /// </remarks>
    public Task<UpdateCapacityProviderOutput> UpdateCapacityProvider(UpdateCapacityProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/capacity-providers/{capacityProviderId}"),
            [new TemplateParam("capacityProviderId", request.CapacityProviderId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCapacityProviderOutput>(),
            UpdateCapacityProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
