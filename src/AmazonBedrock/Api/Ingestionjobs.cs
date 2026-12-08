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
using AmazonBedrock.Requests.Ingestionjobs;

namespace AmazonBedrock.Api;

public sealed class Ingestionjobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Ingestionjobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Ingestion Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIngestionJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIngestionJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a data ingestion job. Data sources are ingested into your knowledge base so that Large Language Models (LLMs) can use your data.
    /// </remarks>
    public Task<GetIngestionJobResponse> GetIngestionJob(GetIngestionJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/ingestionjobs/{ingestionJobId}"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
                new TemplateParam("ingestionJobId", request.IngestionJobId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIngestionJobResponse>(),
            GetIngestionJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Ingestion Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIngestionJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIngestionJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the data ingestion jobs for a data source. The list also includes information about each job.
    /// </remarks>
    public Task<ListIngestionJobsResponse> ListIngestionJobs(ListIngestionJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/ingestionjobs/"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListIngestionJobsResponse>(),
            ListIngestionJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Ingestion Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartIngestionJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartIngestionJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Begins a data ingestion job. Data sources are ingested into your knowledge base so that Large Language Models (LLMs) can use your data.
    /// </remarks>
    public Task<StartIngestionJobResponse> StartIngestionJob(StartIngestionJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/ingestionjobs/"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartIngestionJobResponse>(),
            StartIngestionJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
