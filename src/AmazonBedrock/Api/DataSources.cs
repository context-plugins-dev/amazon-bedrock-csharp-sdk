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
using AmazonBedrock.Requests.DataSources;

namespace AmazonBedrock.Api;

public sealed class DataSources
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataSources(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Connects a knowledge base to a data source. You specify the configuration for the specific data source service in the dataSourceConfiguration field. You can't change the chunkingConfiguration after you create the data source connector.
    /// </remarks>
    public Task<CreateDataSourceResponse> CreateDataSource(CreateDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/knowledgebases/{knowledgeBaseId}/datasources/"),
            [new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataSourceResponse>(),
            CreateDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a data source from a knowledge base.
    /// </remarks>
    public Task<DeleteDataSourceResponse> DeleteDataSource(DeleteDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDataSourceResponse>(),
            DeleteDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a data source.
    /// </remarks>
    public Task<GetDataSourceResponse> GetDataSource(GetDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSourceResponse>(),
            GetDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataSourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataSourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the data sources in a knowledge base and information about each one.
    /// </remarks>
    public Task<ListDataSourcesResponse> ListDataSources(ListDataSourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/knowledgebases/{knowledgeBaseId}/datasources/"),
            [new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataSourcesResponse>(),
            ListDataSourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configurations for a data source connector. You can't change the chunkingConfiguration after you create the data source connector. Specify the existing chunkingConfiguration.
    /// </remarks>
    public Task<UpdateDataSourceResponse> UpdateDataSource(UpdateDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataSourceResponse>(),
            UpdateDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
