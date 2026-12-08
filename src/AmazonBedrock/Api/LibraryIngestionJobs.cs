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
using AmazonBedrock.Requests.LibraryIngestionJobs;

namespace AmazonBedrock.Api;

public sealed class LibraryIngestionJobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LibraryIngestionJobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Data Automation Library Ingestion Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataAutomationLibraryIngestionJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataAutomationLibraryIngestionJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// API used to get status of data automation library ingestion job
    /// </remarks>
    public Task<GetDataAutomationLibraryIngestionJobResponse> GetDataAutomationLibraryIngestionJob(GetDataAutomationLibraryIngestionJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi(
                "/data-automation-libraries/{libraryArn}/library-ingestion-jobs/{jobArn}"),
            [new TemplateParam("libraryArn", request.LibraryArn), new TemplateParam("jobArn", request.JobArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataAutomationLibraryIngestionJobResponse>(),
            GetDataAutomationLibraryIngestionJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Data Automation Library Ingestion Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeDataAutomationLibraryIngestionJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeDataAutomationLibraryIngestionJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Async API: Invoke data automation library ingestion job
    /// </remarks>
    public Task<InvokeDataAutomationLibraryIngestionJobResponse> InvokeDataAutomationLibraryIngestionJob(InvokeDataAutomationLibraryIngestionJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi(
                "/data-automation-libraries/{libraryArn}/library-ingestion-jobs/"),
            [new TemplateParam("libraryArn", request.LibraryArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeDataAutomationLibraryIngestionJobResponse>(),
            InvokeDataAutomationLibraryIngestionJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Automation Library Ingestion Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataAutomationLibraryIngestionJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataAutomationLibraryIngestionJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all data automation library ingestion jobs
    /// </remarks>
    public Task<ListDataAutomationLibraryIngestionJobsResponse> ListDataAutomationLibraryIngestionJobs(ListDataAutomationLibraryIngestionJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi(
                "/data-automation-libraries/{libraryArn}/library-ingestion-jobs/"),
            [new TemplateParam("libraryArn", request.LibraryArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataAutomationLibraryIngestionJobsResponse>(),
            ListDataAutomationLibraryIngestionJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
