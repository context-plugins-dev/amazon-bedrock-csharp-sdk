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
using AmazonBedrock.Requests.ModelCopyJobs;

namespace AmazonBedrock.Api;

public sealed class ModelCopyJobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ModelCopyJobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Model Copy Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateModelCopyJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateModelCopyJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Copies a model to another region so that it can be used there. For more information, see Copy models to be used in other regions in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<CreateModelCopyJobResponse> CreateModelCopyJob(CreateModelCopyJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/model-copy-jobs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateModelCopyJobResponse>(),
            CreateModelCopyJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Model Copy Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetModelCopyJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetModelCopyJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a model copy job. For more information, see Copy models to be used in other regions in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<GetModelCopyJobResponse> GetModelCopyJob(GetModelCopyJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/model-copy-jobs/{jobArn}"),
            [new TemplateParam("jobArn", request.JobArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetModelCopyJobResponse>(),
            GetModelCopyJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Model Copy Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListModelCopyJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListModelCopyJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of model copy jobs that you have submitted. You can filter the jobs to return based on one or more criteria. For more information, see Copy models to be used in other regions in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<ListModelCopyJobsResponse> ListModelCopyJobs(ListModelCopyJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/model-copy-jobs"),
            [],
            [
                new Param("creationTimeAfter", request.CreationTimeAfter?.ToIso8601()),
                new Param("creationTimeBefore", request.CreationTimeBefore?.ToIso8601()),
                new Param("statusEquals", request.StatusEquals),
                new Param("sourceAccountEquals", request.SourceAccountEquals),
                new Param("sourceModelArnEquals", request.SourceModelArnEquals),
                new Param("outputModelNameContains", request.OutputModelNameContains),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListModelCopyJobsResponse>(),
            ListModelCopyJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
