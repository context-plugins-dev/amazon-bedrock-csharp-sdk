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
using AmazonBedrock.Requests.Blueprints;

namespace AmazonBedrock.Api;

public sealed class Blueprints
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Blueprints(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Blueprint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateBlueprintResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBlueprintError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon Bedrock Data Automation Blueprint
    /// </remarks>
    public Task<CreateBlueprintResponse> CreateBlueprint(CreateBlueprintRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/blueprints/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBlueprintResponse>(),
            CreateBlueprintError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Blueprint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteBlueprintError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an existing Amazon Bedrock Data Automation Blueprint
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteBlueprint(DeleteBlueprintRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/blueprints/{blueprintArn}/"),
            [new TemplateParam("blueprintArn", request.BlueprintArn)],
            [new Param("blueprintVersion", request.BlueprintVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteBlueprintError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Blueprint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetBlueprintResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBlueprintError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an existing Amazon Bedrock Data Automation Blueprint
    /// </remarks>
    public Task<GetBlueprintResponse> GetBlueprint(GetBlueprintRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/blueprints/{blueprintArn}/"),
            [new TemplateParam("blueprintArn", request.BlueprintArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetBlueprintResponse>(),
            GetBlueprintError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Blueprints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBlueprintsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBlueprintsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all existing Amazon Bedrock Data Automation Blueprints
    /// </remarks>
    public Task<ListBlueprintsResponse> ListBlueprints(ListBlueprintsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/blueprints/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListBlueprintsResponse>(),
            ListBlueprintsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Blueprint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateBlueprintResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBlueprintError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing Amazon Bedrock Data Automation Blueprint
    /// </remarks>
    public Task<UpdateBlueprintResponse> UpdateBlueprint(UpdateBlueprintRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/blueprints/{blueprintArn}/"),
            [new TemplateParam("blueprintArn", request.BlueprintArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateBlueprintResponse>(),
            UpdateBlueprintError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
