using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonBedrock.Core;
using AmazonBedrock.Core.Exceptions;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Core.Request;
using AmazonBedrock.Core.Response;
using AmazonBedrock.Errors;
using AmazonBedrock.Models;
using AmazonBedrock.Requests.EvaluationJobs;

namespace AmazonBedrock.Api;

public sealed class EvaluationJobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EvaluationJobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Delete Evaluation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDeleteEvaluationJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDeleteEvaluationJobApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a batch of evaluation jobs. An evaluation job can only be deleted if it has following status FAILED, COMPLETED, and STOPPED. You can request up to 25 model evaluation jobs be deleted in a single request.
    /// </remarks>
    public Task<BatchDeleteEvaluationJobResponse> BatchDeleteEvaluationJob(BatchDeleteEvaluationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/evaluation-jobs/batch-delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteEvaluationJobResponse>(),
            BatchDeleteEvaluationJobApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Evaluation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEvaluationJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEvaluationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an evaluation job.
    /// </remarks>
    public Task<CreateEvaluationJobResponse> CreateEvaluationJob(CreateEvaluationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/evaluation-jobs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEvaluationJobResponse>(),
            CreateEvaluationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evaluation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEvaluationJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEvaluationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about an evaluation job, such as the status of the job.
    /// </remarks>
    public Task<GetEvaluationJobResponse> GetEvaluationJob(GetEvaluationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/evaluation-jobs/{jobIdentifier}"),
            [new TemplateParam("jobIdentifier", request.JobIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvaluationJobResponse>(),
            GetEvaluationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Evaluation Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEvaluationJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEvaluationJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all existing evaluation jobs.
    /// </remarks>
    public Task<ListEvaluationJobsResponse> ListEvaluationJobs(ListEvaluationJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/evaluation-jobs"),
            [],
            [
                new Param("creationTimeAfter", request.CreationTimeAfter?.ToIso8601()),
                new Param("creationTimeBefore", request.CreationTimeBefore?.ToIso8601()),
                new Param("statusEquals", request.StatusEquals),
                new Param("applicationTypeEquals", request.ApplicationTypeEquals),
                new Param("nameContains", request.NameContains),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEvaluationJobsResponse>(),
            ListEvaluationJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
