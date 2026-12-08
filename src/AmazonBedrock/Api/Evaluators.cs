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
using AmazonBedrock.Requests.Evaluators;

namespace AmazonBedrock.Api;

public sealed class Evaluators
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Evaluators(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Evaluator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEvaluatorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEvaluatorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a custom evaluator for agent quality assessment. Custom evaluators can use either LLM-as-a-Judge configurations with user-defined prompts, rating scales, and model settings, or code-based configurations with customer-managed Lambda functions to evaluate agent performance at tool call, trace, or session levels.
    /// </remarks>
    public Task<CreateEvaluatorResponse> CreateEvaluator(CreateEvaluatorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/evaluators/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEvaluatorResponse>(),
            CreateEvaluatorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Evaluator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteEvaluatorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEvaluatorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a custom evaluator. Builtin evaluators cannot be deleted. The evaluator must not be referenced by any active online evaluation configurations.
    /// </remarks>
    public Task<DeleteEvaluatorResponse> DeleteEvaluator(DeleteEvaluatorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/evaluators/{evaluatorId}"),
            [new TemplateParam("evaluatorId", request.EvaluatorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteEvaluatorResponse>(),
            DeleteEvaluatorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evaluator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEvaluatorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEvaluatorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about an evaluator, including its configuration, status, and metadata. Works with both built-in and custom evaluators.
    /// </remarks>
    public Task<GetEvaluatorResponse> GetEvaluator(GetEvaluatorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/evaluators/{evaluatorId}"),
            [new TemplateParam("evaluatorId", request.EvaluatorId)],
            [new Param("includedData", request.IncludedData)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvaluatorResponse>(),
            GetEvaluatorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Evaluators
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEvaluatorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEvaluatorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all available evaluators, including both builtin evaluators provided by the service and custom evaluators created by the user.
    /// </remarks>
    public Task<ListEvaluatorsResponse> ListEvaluators(ListEvaluatorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/evaluators"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListEvaluatorsResponse>(),
            ListEvaluatorsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Evaluator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateEvaluatorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEvaluatorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a custom evaluator's configuration, description, or evaluation level. Built-in evaluators cannot be updated. The evaluator must not be locked for modification.
    /// </remarks>
    public Task<UpdateEvaluatorResponse> UpdateEvaluator(UpdateEvaluatorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/evaluators/{evaluatorId}"),
            [new TemplateParam("evaluatorId", request.EvaluatorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEvaluatorResponse>(),
            UpdateEvaluatorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
