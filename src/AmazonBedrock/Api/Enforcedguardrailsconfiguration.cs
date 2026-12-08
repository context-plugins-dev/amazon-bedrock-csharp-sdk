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
using AmazonBedrock.Requests.Enforcedguardrailsconfiguration;

namespace AmazonBedrock.Api;

public sealed class Enforcedguardrailsconfiguration
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Enforcedguardrailsconfiguration(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Enforced Guardrail Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEnforcedGuardrailConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the account-level enforced guardrail configuration.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteEnforcedGuardrailConfiguration(DeleteEnforcedGuardrailConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/enforcedGuardrailsConfiguration/{configId}"),
            [new TemplateParam("configId", request.ConfigId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteEnforcedGuardrailConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Enforced Guardrails Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEnforcedGuardrailsConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEnforcedGuardrailsConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the account-level enforced guardrail configurations.
    /// </remarks>
    public Task<ListEnforcedGuardrailsConfigurationResponse> ListEnforcedGuardrailsConfiguration(ListEnforcedGuardrailsConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/enforcedGuardrailsConfiguration"),
            [],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEnforcedGuardrailsConfigurationResponse>(),
            ListEnforcedGuardrailsConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Enforced Guardrail Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutEnforcedGuardrailConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutEnforcedGuardrailConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the account-level enforced guardrail configuration.
    /// </remarks>
    public Task<PutEnforcedGuardrailConfigurationResponse> PutEnforcedGuardrailConfiguration(PutEnforcedGuardrailConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/enforcedGuardrailsConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutEnforcedGuardrailConfigurationResponse>(),
            PutEnforcedGuardrailConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
