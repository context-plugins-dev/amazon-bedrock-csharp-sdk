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
using AmazonBedrock.Requests.OnlineEvaluationConfigs;

namespace AmazonBedrock.Api;

public sealed class OnlineEvaluationConfigs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal OnlineEvaluationConfigs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Online Evaluation Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateOnlineEvaluationConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateOnlineEvaluationConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an online evaluation configuration for continuous monitoring of agent performance. Online evaluation automatically samples live traffic from CloudWatch logs at specified rates and applies evaluators to assess agent quality in production.
    /// </remarks>
    public Task<CreateOnlineEvaluationConfigResponse> CreateOnlineEvaluationConfig(CreateOnlineEvaluationConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/online-evaluation-configs/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateOnlineEvaluationConfigResponse>(),
            CreateOnlineEvaluationConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Online Evaluation Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteOnlineEvaluationConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteOnlineEvaluationConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an online evaluation configuration and stops any ongoing evaluation processes associated with it.
    /// </remarks>
    public Task<DeleteOnlineEvaluationConfigResponse> DeleteOnlineEvaluationConfig(DeleteOnlineEvaluationConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/online-evaluation-configs/{onlineEvaluationConfigId}"),
            [new TemplateParam("onlineEvaluationConfigId", request.OnlineEvaluationConfigId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteOnlineEvaluationConfigResponse>(),
            DeleteOnlineEvaluationConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Online Evaluation Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetOnlineEvaluationConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOnlineEvaluationConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about an online evaluation configuration, including its rules, data sources, evaluators, and execution status.
    /// </remarks>
    public Task<GetOnlineEvaluationConfigResponse> GetOnlineEvaluationConfig(GetOnlineEvaluationConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/online-evaluation-configs/{onlineEvaluationConfigId}"),
            [new TemplateParam("onlineEvaluationConfigId", request.OnlineEvaluationConfigId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetOnlineEvaluationConfigResponse>(),
            GetOnlineEvaluationConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Online Evaluation Configs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOnlineEvaluationConfigsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOnlineEvaluationConfigsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all online evaluation configurations in the account, providing summary information about each configuration's status and settings.
    /// </remarks>
    public Task<ListOnlineEvaluationConfigsResponse> ListOnlineEvaluationConfigs(ListOnlineEvaluationConfigsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/online-evaluation-configs"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListOnlineEvaluationConfigsResponse>(),
            ListOnlineEvaluationConfigsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Online Evaluation Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateOnlineEvaluationConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateOnlineEvaluationConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an online evaluation configuration's settings, including rules, data sources, evaluators, and execution status. Changes take effect immediately for ongoing evaluations.
    /// </remarks>
    public Task<UpdateOnlineEvaluationConfigResponse> UpdateOnlineEvaluationConfig(UpdateOnlineEvaluationConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/online-evaluation-configs/{onlineEvaluationConfigId}"),
            [new TemplateParam("onlineEvaluationConfigId", request.OnlineEvaluationConfigId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateOnlineEvaluationConfigResponse>(),
            UpdateOnlineEvaluationConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
