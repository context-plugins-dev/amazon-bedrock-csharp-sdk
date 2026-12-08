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
using AmazonBedrock.Requests.Examples;

namespace AmazonBedrock.Api;

public sealed class Examples
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Examples(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Dataset Examples
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddDatasetExamplesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddDatasetExamplesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds examples to the dataset's DRAFT. All examples are validated against the dataset's schema type before any writes occur. If any example fails validation, the entire batch is rejected (all-or-nothing semantics).
    /// </remarks>
    public Task<AddDatasetExamplesResponse> AddDatasetExamples(AddDatasetExamplesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/datasets/{datasetId}/examples/add"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddDatasetExamplesResponse>(),
            AddDatasetExamplesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Dataset Examples
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDatasetExamplesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDatasetExamplesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes specific examples by ID from DRAFT. All example IDs are validated before any deletes occur. If any ID does not exist in DRAFT, the entire batch is rejected (all-or-nothing semantics).
    /// </remarks>
    public Task<DeleteDatasetExamplesResponse> DeleteDatasetExamples(DeleteDatasetExamplesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/datasets/{datasetId}/examples/delete"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteDatasetExamplesResponse>(),
            DeleteDatasetExamplesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dataset Examples
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDatasetExamplesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDatasetExamplesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns paginated examples from the dataset. The server embeds the resolved version in the pagination token. Once pagination begins, all subsequent pages are pinned to that version regardless of concurrent mutations.
    /// </remarks>
    public Task<ListDatasetExamplesResponse> ListDatasetExamples(ListDatasetExamplesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/datasets/{datasetId}/examples"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [
                new Param("datasetVersion", request.DatasetVersion),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatasetExamplesResponse>(),
            ListDatasetExamplesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Dataset Examples
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDatasetExamplesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDatasetExamplesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates multiple existing examples in-place on DRAFT. All examples are validated against the dataset's schema type before any writes occur. If any example fails validation, the entire batch is rejected (all-or-nothing semantics).
    /// </remarks>
    public Task<UpdateDatasetExamplesResponse> UpdateDatasetExamples(UpdateDatasetExamplesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/datasets/{datasetId}/examples/update"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDatasetExamplesResponse>(),
            UpdateDatasetExamplesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
