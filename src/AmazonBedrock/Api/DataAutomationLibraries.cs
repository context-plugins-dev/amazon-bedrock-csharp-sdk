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
using AmazonBedrock.Requests.DataAutomationLibraries;

namespace AmazonBedrock.Api;

public sealed class DataAutomationLibraries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataAutomationLibraries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Data Automation Library
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataAutomationLibraryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataAutomationLibraryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon Bedrock Data Automation Library
    /// </remarks>
    public Task<CreateDataAutomationLibraryResponse> CreateDataAutomationLibrary(CreateDataAutomationLibraryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/data-automation-libraries/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataAutomationLibraryResponse>(),
            CreateDataAutomationLibraryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Automation Library
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDataAutomationLibraryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDataAutomationLibraryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an existing Amazon Bedrock Data Automation Library
    /// </remarks>
    public Task<DeleteDataAutomationLibraryResponse> DeleteDataAutomationLibrary(DeleteDataAutomationLibraryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/data-automation-libraries/{libraryArn}/"),
            [new TemplateParam("libraryArn", request.LibraryArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDataAutomationLibraryResponse>(),
            DeleteDataAutomationLibraryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Automation Library
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataAutomationLibraryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataAutomationLibraryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an existing Amazon Bedrock Data Automation Library
    /// </remarks>
    public Task<GetDataAutomationLibraryResponse> GetDataAutomationLibrary(GetDataAutomationLibraryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/data-automation-libraries/{libraryArn}/"),
            [new TemplateParam("libraryArn", request.LibraryArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataAutomationLibraryResponse>(),
            GetDataAutomationLibraryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Automation Libraries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataAutomationLibrariesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataAutomationLibrariesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all existing Amazon Bedrock Data Automation Libraries
    /// </remarks>
    public Task<ListDataAutomationLibrariesResponse> ListDataAutomationLibraries(ListDataAutomationLibrariesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/data-automation-libraries/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataAutomationLibrariesResponse>(),
            ListDataAutomationLibrariesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Automation Library
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDataAutomationLibraryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDataAutomationLibraryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing Amazon Bedrock Data Automation Library
    /// </remarks>
    public Task<UpdateDataAutomationLibraryResponse> UpdateDataAutomationLibrary(UpdateDataAutomationLibraryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/data-automation-libraries/{libraryArn}/"),
            [new TemplateParam("libraryArn", request.LibraryArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataAutomationLibraryResponse>(),
            UpdateDataAutomationLibraryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
