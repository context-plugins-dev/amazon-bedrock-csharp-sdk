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
using AmazonBedrock.Requests.Registries;

namespace AmazonBedrock.Api;

public sealed class Registries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Registries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Registry
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRegistryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRegistryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new registry in your Amazon Web Services account. A registry serves as a centralized catalog for organizing and managing registry records, including MCP servers, A2A agents, agent skills, and custom resource types. If you specify CUSTOM_JWT as the authorizerType, you must provide an authorizerConfiguration.
    /// </remarks>
    public Task<CreateRegistryResponse> CreateRegistry(CreateRegistryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRegistryResponse>(),
            CreateRegistryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Registry
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteRegistryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRegistryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a registry. The registry must contain zero records before it can be deleted. This operation initiates the deletion process asynchronously.
    /// </remarks>
    public Task<DeleteRegistryResponse> DeleteRegistry(DeleteRegistryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries/{registryId}"),
            [new TemplateParam("registryId", request.RegistryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRegistryResponse>(),
            DeleteRegistryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Registry
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRegistryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRegistryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific registry.
    /// </remarks>
    public Task<GetRegistryResponse> GetRegistry(GetRegistryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries/{registryId}"),
            [new TemplateParam("registryId", request.RegistryId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRegistryResponse>(),
            GetRegistryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Registries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRegistriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRegistriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all registries in the account. You can optionally filter results by status using the status parameter, or by authorizer type using the authorizerType parameter.
    /// </remarks>
    public Task<ListRegistriesResponse> ListRegistries(ListRegistriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("status", request.Status),
                new Param("authorizerType", request.AuthorizerType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRegistriesResponse>(),
            ListRegistriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Registry
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRegistryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRegistryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing registry. This operation uses PATCH semantics, so you only need to specify the fields you want to change.
    /// </remarks>
    public Task<UpdateRegistryResponse> UpdateRegistry(UpdateRegistryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries/{registryId}"),
            [new TemplateParam("registryId", request.RegistryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRegistryResponse>(),
            UpdateRegistryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
