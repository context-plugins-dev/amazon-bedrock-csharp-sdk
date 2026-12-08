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
using AmazonBedrock.Requests.ConfigurationBundles;

namespace AmazonBedrock.Api;

public sealed class ConfigurationBundles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConfigurationBundles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Configuration Bundle
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConfigurationBundleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConfigurationBundleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new configuration bundle resource. A configuration bundle stores versioned component configurations for agent evaluation workflows.
    /// </remarks>
    public Task<CreateConfigurationBundleResponse> CreateConfigurationBundle(CreateConfigurationBundleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/configuration-bundles/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConfigurationBundleResponse>(),
            CreateConfigurationBundleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Configuration Bundle
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteConfigurationBundleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConfigurationBundleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a configuration bundle and all of its versions.
    /// </remarks>
    public Task<DeleteConfigurationBundleResponse> DeleteConfigurationBundle(DeleteConfigurationBundleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/configuration-bundles/{bundleId}"),
            [new TemplateParam("bundleId", request.BundleId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteConfigurationBundleResponse>(),
            DeleteConfigurationBundleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Configuration Bundle
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConfigurationBundleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConfigurationBundleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the latest version of a configuration bundle. By default, returns the latest version on the mainline branch. Use GetConfigurationBundleVersion to retrieve a specific historical version.
    /// </remarks>
    public Task<GetConfigurationBundleResponse> GetConfigurationBundle(GetConfigurationBundleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/configuration-bundles/{bundleId}"),
            [new TemplateParam("bundleId", request.BundleId)],
            [new Param("branchName", request.BranchName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConfigurationBundleResponse>(),
            GetConfigurationBundleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configuration Bundles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConfigurationBundlesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConfigurationBundlesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all configuration bundles in the account.
    /// </remarks>
    public Task<ListConfigurationBundlesResponse> ListConfigurationBundles(ListConfigurationBundlesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/configuration-bundles"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfigurationBundlesResponse>(),
            ListConfigurationBundlesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Configuration Bundle
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConfigurationBundleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConfigurationBundleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a configuration bundle by creating a new version with the specified changes. Each update creates a new version in the version history.
    /// </remarks>
    public Task<UpdateConfigurationBundleResponse> UpdateConfigurationBundle(UpdateConfigurationBundleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/configuration-bundles/{bundleId}"),
            [new TemplateParam("bundleId", request.BundleId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConfigurationBundleResponse>(),
            UpdateConfigurationBundleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
