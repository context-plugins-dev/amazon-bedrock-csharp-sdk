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
using AmazonBedrock.Requests.LoggingApi;

namespace AmazonBedrock.Api;

public sealed class LoggingApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LoggingApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Model Invocation Logging Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteModelInvocationLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete the invocation logging.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteModelInvocationLoggingConfiguration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/logging/modelinvocations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteModelInvocationLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Model Invocation Logging Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetModelInvocationLoggingConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetModelInvocationLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the current configuration values for model invocation logging.
    /// </remarks>
    public Task<GetModelInvocationLoggingConfigurationResponse> GetModelInvocationLoggingConfiguration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/logging/modelinvocations"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetModelInvocationLoggingConfigurationResponse>(),
            GetModelInvocationLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Model Invocation Logging Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutModelInvocationLoggingConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Set the configuration values for model invocation logging.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> PutModelInvocationLoggingConfiguration(PutModelInvocationLoggingConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/logging/modelinvocations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            PutModelInvocationLoggingConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
