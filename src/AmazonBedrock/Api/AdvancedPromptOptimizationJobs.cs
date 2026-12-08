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
using AmazonBedrock.Requests.AdvancedPromptOptimizationJobs;

namespace AmazonBedrock.Api;

public sealed class AdvancedPromptOptimizationJobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AdvancedPromptOptimizationJobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Delete Advanced Prompt Optimization Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDeleteAdvancedPromptOptimizationJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDeleteAdvancedPromptOptimizationJobApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes one or more advanced prompt optimization jobs.
    /// </remarks>
    public Task<BatchDeleteAdvancedPromptOptimizationJobResponse> BatchDeleteAdvancedPromptOptimizationJob(BatchDeleteAdvancedPromptOptimizationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/advanced-prompt-optimization-job/batch-delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteAdvancedPromptOptimizationJobResponse>(),
            BatchDeleteAdvancedPromptOptimizationJobApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Advanced Prompt Optimization Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAdvancedPromptOptimizationJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAdvancedPromptOptimizationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an advanced prompt optimization job. The job optimizes your prompt templates for specific models using your evaluation dataset and criteria.
    /// </remarks>
    public Task<CreateAdvancedPromptOptimizationJobResponse> CreateAdvancedPromptOptimizationJob(CreateAdvancedPromptOptimizationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/advanced-prompt-optimization-jobs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAdvancedPromptOptimizationJobResponse>(),
            CreateAdvancedPromptOptimizationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Advanced Prompt Optimization Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAdvancedPromptOptimizationJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAdvancedPromptOptimizationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about an advanced prompt optimization job.
    /// </remarks>
    public Task<GetAdvancedPromptOptimizationJobResponse> GetAdvancedPromptOptimizationJob(GetAdvancedPromptOptimizationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/advanced-prompt-optimization-jobs/{jobIdentifier}"),
            [new TemplateParam("jobIdentifier", request.JobIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAdvancedPromptOptimizationJobResponse>(),
            GetAdvancedPromptOptimizationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Advanced Prompt Optimization Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAdvancedPromptOptimizationJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAdvancedPromptOptimizationJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the advanced prompt optimization jobs in your account.
    /// </remarks>
    public Task<ListAdvancedPromptOptimizationJobsResponse> ListAdvancedPromptOptimizationJobs(ListAdvancedPromptOptimizationJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/advanced-prompt-optimization-jobs"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAdvancedPromptOptimizationJobsResponse>(),
            ListAdvancedPromptOptimizationJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
