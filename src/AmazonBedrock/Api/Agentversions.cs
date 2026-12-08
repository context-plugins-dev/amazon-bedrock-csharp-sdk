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
using AmazonBedrock.Requests.Agentversions;

namespace AmazonBedrock.Api;

public sealed class Agentversions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Agentversions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Agent Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAgentVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAgentVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a version of an agent.
    /// </remarks>
    public Task<DeleteAgentVersionResponse> DeleteAgentVersion(DeleteAgentVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/agentversions/{agentVersion}/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentVersion", request.AgentVersion)],
            [new Param("skipResourceInUseCheck", request.SkipResourceInUseCheck)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAgentVersionResponse>(),
            DeleteAgentVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets details about a version of an agent.
    /// </remarks>
    public Task<GetAgentVersionResponse> GetAgentVersion(GetAgentVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/agentversions/{agentVersion}/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentVersion", request.AgentVersion)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentVersionResponse>(),
            GetAgentVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of an agent and information about each version.
    /// </remarks>
    public Task<ListAgentVersionsResponse> ListAgentVersions(ListAgentVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/agentversions/"),
            [new TemplateParam("agentId", request.AgentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAgentVersionsResponse>(),
            ListAgentVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
