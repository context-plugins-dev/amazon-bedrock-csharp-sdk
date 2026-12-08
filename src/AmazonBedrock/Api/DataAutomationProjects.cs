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
using AmazonBedrock.Requests.DataAutomationProjects;

namespace AmazonBedrock.Api;

public sealed class DataAutomationProjects
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataAutomationProjects(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Data Automation Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataAutomationProjectResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataAutomationProjectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon Bedrock Data Automation Project
    /// </remarks>
    public Task<CreateDataAutomationProjectResponse> CreateDataAutomationProject(CreateDataAutomationProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/data-automation-projects/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataAutomationProjectResponse>(),
            CreateDataAutomationProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Automation Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDataAutomationProjectResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDataAutomationProjectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an existing Amazon Bedrock Data Automation Project
    /// </remarks>
    public Task<DeleteDataAutomationProjectResponse> DeleteDataAutomationProject(DeleteDataAutomationProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/data-automation-projects/{projectArn}/"),
            [new TemplateParam("projectArn", request.ProjectArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDataAutomationProjectResponse>(),
            DeleteDataAutomationProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Automation Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataAutomationProjectResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataAutomationProjectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an existing Amazon Bedrock Data Automation Project
    /// </remarks>
    public Task<GetDataAutomationProjectResponse> GetDataAutomationProject(GetDataAutomationProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/data-automation-projects/{projectArn}/"),
            [new TemplateParam("projectArn", request.ProjectArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetDataAutomationProjectResponse>(),
            GetDataAutomationProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Automation Projects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataAutomationProjectsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataAutomationProjectsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all existing Amazon Bedrock Data Automation Projects
    /// </remarks>
    public Task<ListDataAutomationProjectsResponse> ListDataAutomationProjects(ListDataAutomationProjectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/data-automation-projects/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataAutomationProjectsResponse>(),
            ListDataAutomationProjectsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Automation Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDataAutomationProjectResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDataAutomationProjectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing Amazon Bedrock Data Automation Project
    /// </remarks>
    public Task<UpdateDataAutomationProjectResponse> UpdateDataAutomationProject(UpdateDataAutomationProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/data-automation-projects/{projectArn}/"),
            [new TemplateParam("projectArn", request.ProjectArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataAutomationProjectResponse>(),
            UpdateDataAutomationProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
