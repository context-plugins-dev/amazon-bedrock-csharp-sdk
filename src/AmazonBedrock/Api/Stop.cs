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
using AmazonBedrock.Requests.Stop;

namespace AmazonBedrock.Api;

public sealed class Stop
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Stop(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Stop Advanced Prompt Optimization Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopAdvancedPromptOptimizationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops an advanced prompt optimization job that is in progress.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StopAdvancedPromptOptimizationJob(StopAdvancedPromptOptimizationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/advanced-prompt-optimization-jobs/{jobIdentifier}/stop"),
            [new TemplateParam("jobIdentifier", request.JobIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopAdvancedPromptOptimizationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Batch Evaluation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopBatchEvaluationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopBatchEvaluationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a running batch evaluation. Sessions that have already been evaluated retain their results.
    /// </remarks>
    public Task<StopBatchEvaluationResponse> StopBatchEvaluation(StopBatchEvaluationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evaluations/batch-evaluate/{batchEvaluationId}/stop"),
            [new TemplateParam("batchEvaluationId", request.BatchEvaluationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopBatchEvaluationResponse>(),
            StopBatchEvaluationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Evaluation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopEvaluationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops an evaluation job that is current being created or running.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StopEvaluationJob(StopEvaluationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/evaluation-job/{jobIdentifier}/stop"),
            [new TemplateParam("jobIdentifier", request.JobIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopEvaluationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Flow Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopFlowExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopFlowExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops an Amazon Bedrock flow's execution. This operation prevents further processing of the flow and changes the execution status to Aborted.
    /// </remarks>
    public Task<StopFlowExecutionResponse> StopFlowExecution(StopFlowExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary(
                "/flows/{flowIdentifier}/aliases/{flowAliasIdentifier}/executions/{executionIdentifier}/stop"),
            [
                new TemplateParam("flowIdentifier", request.FlowIdentifier),
                new TemplateParam("flowAliasIdentifier", request.FlowAliasIdentifier),
                new TemplateParam("executionIdentifier", request.ExecutionIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopFlowExecutionResponse>(),
            StopFlowExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Ingestion Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopIngestionJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopIngestionJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a currently running data ingestion job. You can send a StartIngestionJob request again to ingest the rest of your data when you are ready.
    /// </remarks>
    public Task<StopIngestionJobResponse> StopIngestionJob(StopIngestionJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/ingestionjobs/{ingestionJobId}/stop"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
                new TemplateParam("ingestionJobId", request.IngestionJobId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopIngestionJobResponse>(),
            StopIngestionJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Model Customization Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopModelCustomizationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops an active model customization job. For more information, see Custom models in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StopModelCustomizationJob(StopModelCustomizationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/model-customization-jobs/{jobIdentifier}/stop"),
            [new TemplateParam("jobIdentifier", request.JobIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopModelCustomizationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Model Invocation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopModelInvocationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a batch inference job. You're only charged for tokens that were already processed. For more information, see Stop a batch inference job.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StopModelInvocationJob(StopModelInvocationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/model-invocation-job/{jobIdentifier}/stop"),
            [new TemplateParam("jobIdentifier", request.JobIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopModelInvocationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
