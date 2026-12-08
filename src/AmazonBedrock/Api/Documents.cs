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
using AmazonBedrock.Requests.Documents;

namespace AmazonBedrock.Api;

public sealed class Documents
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Documents(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Knowledge Base Documents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteKnowledgeBaseDocumentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteKnowledgeBaseDocumentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes documents from a data source and syncs the changes to the knowledge base that is connected to it. For more information, see Ingest changes directly into a knowledge base in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<DeleteKnowledgeBaseDocumentsResponse> DeleteKnowledgeBaseDocuments(DeleteKnowledgeBaseDocumentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/documents/deleteDocuments"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteKnowledgeBaseDocumentsResponse>(),
            DeleteKnowledgeBaseDocumentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Knowledge Base Documents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetKnowledgeBaseDocumentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetKnowledgeBaseDocumentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves specific documents from a data source that is connected to a knowledge base. For more information, see Ingest changes directly into a knowledge base in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<GetKnowledgeBaseDocumentsResponse> GetKnowledgeBaseDocuments(GetKnowledgeBaseDocumentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/documents/getDocuments"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetKnowledgeBaseDocumentsResponse>(),
            GetKnowledgeBaseDocumentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ingest Knowledge Base Documents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IngestKnowledgeBaseDocumentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="IngestKnowledgeBaseDocumentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Ingests documents directly into the knowledge base that is connected to the data source. The dataSourceType specified in the content for each document must match the type of the data source that you specify in the header. For more information, see Ingest changes directly into a knowledge base in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<IngestKnowledgeBaseDocumentsResponse> IngestKnowledgeBaseDocuments(IngestKnowledgeBaseDocumentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/documents"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IngestKnowledgeBaseDocumentsResponse>(),
            IngestKnowledgeBaseDocumentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Knowledge Base Documents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListKnowledgeBaseDocumentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListKnowledgeBaseDocumentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves all the documents contained in a data source that is connected to a knowledge base. For more information, see Ingest changes directly into a knowledge base in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<ListKnowledgeBaseDocumentsResponse> ListKnowledgeBaseDocuments(ListKnowledgeBaseDocumentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/documents"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListKnowledgeBaseDocumentsResponse>(),
            ListKnowledgeBaseDocumentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
