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
using AmazonBedrock.Requests.Evaluations;

namespace AmazonBedrock.Api;

public sealed class Evaluations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Evaluations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Batch Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteBatchEvaluationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteBatchEvaluationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a batch evaluation and its associated results.
    /// </remarks>
    public Task<DeleteBatchEvaluationResponse> DeleteBatchEvaluation(DeleteBatchEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluations/batch-evaluate/{batchEvaluationId}"),
            [new TemplateParam("batchEvaluationId", request.BatchEvaluationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteBatchEvaluationResponse>(),
            DeleteBatchEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Evaluate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EvaluateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EvaluateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Performs on-demand evaluation of agent traces using a specified evaluator. This synchronous API accepts traces in OpenTelemetry format and returns immediate scoring results with detailed explanations.
    /// </remarks>
    public Task<EvaluateResponse> Evaluate(EvaluateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluations/evaluate/{evaluatorId}"),
            [new TemplateParam("evaluatorId", request.EvaluatorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EvaluateResponse>(),
            EvaluateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Batch Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetBatchEvaluationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBatchEvaluationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about a batch evaluation, including its status, configuration, results, and any error details.
    /// </remarks>
    public Task<GetBatchEvaluationResponse> GetBatchEvaluation(GetBatchEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluations/batch-evaluate/{batchEvaluationId}"),
            [new TemplateParam("batchEvaluationId", request.BatchEvaluationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBatchEvaluationResponse>(),
            GetBatchEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Batch Evaluations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBatchEvaluationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBatchEvaluationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all batch evaluations in the account, providing summary information about each evaluation's status and configuration.
    /// </remarks>
    public Task<ListBatchEvaluationsResponse> ListBatchEvaluations(ListBatchEvaluationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluations/batch-evaluate"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBatchEvaluationsResponse>(),
            ListBatchEvaluationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Batch Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartBatchEvaluationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartBatchEvaluationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a batch evaluation job that evaluates agent performance across multiple sessions. Batch evaluations pull agent traces from CloudWatch Logs or an existing online evaluation configuration and run specified evaluators and insights against them.
    /// </remarks>
    public Task<StartBatchEvaluationResponse> StartBatchEvaluation(StartBatchEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluations/batch-evaluate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartBatchEvaluationResponse>(),
            StartBatchEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
