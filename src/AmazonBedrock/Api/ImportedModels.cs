using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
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
using AmazonBedrock.Requests.ImportedModels;

namespace AmazonBedrock.Api;

public sealed class ImportedModels
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ImportedModels(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Imported Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteImportedModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a custom model that you imported earlier. For more information, see Import a customized model in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteImportedModel(DeleteImportedModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/imported-models/{modelIdentifier}"),
            [new TemplateParam("modelIdentifier", request.ModelIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteImportedModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Imported Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetImportedModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetImportedModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets properties associated with a customized model you imported.
    /// </remarks>
    public Task<GetImportedModelResponse> GetImportedModel(GetImportedModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/imported-models/{modelIdentifier}"),
            [new TemplateParam("modelIdentifier", request.ModelIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetImportedModelResponse>(),
            GetImportedModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Imported Models
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListImportedModelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListImportedModelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of models you've imported. You can filter the results to return based on one or more criteria. For more information, see Import a customized model in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<ListImportedModelsResponse> ListImportedModels(ListImportedModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/imported-models"),
            [],
            [
                new Param("creationTimeBefore", request.CreationTimeBefore?.ToIso8601()),
                new Param("creationTimeAfter", request.CreationTimeAfter?.ToIso8601()),
                new Param("nameContains", request.NameContains),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListImportedModelsResponse>(),
            ListImportedModelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
