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
using AmazonBedrock.Requests.ModelImportJobs;

namespace AmazonBedrock.Api;

public sealed class ModelImportJobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ModelImportJobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Model Import Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateModelImportJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateModelImportJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a model import job to import model that you have customized in other environments, such as Amazon SageMaker. For more information, see Import a customized model
    /// </remarks>
    public Task<CreateModelImportJobResponse> CreateModelImportJob(CreateModelImportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/model-import-jobs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateModelImportJobResponse>(),
            CreateModelImportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Model Import Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetModelImportJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetModelImportJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the properties associated with import model job, including the status of the job. For more information, see Import a customized model in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<GetModelImportJobResponse> GetModelImportJob(GetModelImportJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/model-import-jobs/{jobIdentifier}"),
            [new TemplateParam("jobIdentifier", request.JobIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetModelImportJobResponse>(),
            GetModelImportJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Model Import Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListModelImportJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListModelImportJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of import jobs you've submitted. You can filter the results to return based on one or more criteria. For more information, see Import a customized model in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<ListModelImportJobsResponse> ListModelImportJobs(ListModelImportJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/model-import-jobs"),
            [],
            [
                new Param("creationTimeAfter", request.CreationTimeAfter?.ToIso8601()),
                new Param("creationTimeBefore", request.CreationTimeBefore?.ToIso8601()),
                new Param("statusEquals", request.StatusEquals),
                new Param("nameContains", request.NameContains),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListModelImportJobsResponse>(),
            ListModelImportJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
