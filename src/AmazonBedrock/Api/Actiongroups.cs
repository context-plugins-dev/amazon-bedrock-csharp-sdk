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
using AmazonBedrock.Requests.Actiongroups;

namespace AmazonBedrock.Api;

public sealed class Actiongroups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Actiongroups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Agent Action Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAgentActionGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAgentActionGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an action group for an agent. An action group represents the actions that an agent can carry out for the customer by defining the APIs that an agent can call and the logic for calling them. To allow your agent to request the user for additional information when trying to complete a task, add an action group with the parentActionGroupSignature field set to AMAZON.UserInput. To allow your agent to generate, run, and troubleshoot code when trying to complete a task, add an action group with the parentActionGroupSignature field set to AMAZON.CodeInterpreter. You must leave the description, apiSchema, and actionGroupExecutor fields blank for this action group. During orchestration, if your agent determines that it needs to invoke an API in an action group, but doesn't have enough information to complete the API request, it will invoke this action group instead and return an Observation reprompting the user for more information.
    /// </remarks>
    public Task<CreateAgentActionGroupResponse> CreateAgentActionGroup(CreateAgentActionGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/agentversions/{agentVersion}/actiongroups/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentVersion", request.AgentVersion)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAgentActionGroupResponse>(),
            CreateAgentActionGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Agent Action Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAgentActionGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an action group in an agent.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAgentActionGroup(DeleteAgentActionGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/actiongroups/{actionGroupId}/"),
            [
                new TemplateParam("agentId", request.AgentId),
                new TemplateParam("agentVersion", request.AgentVersion),
                new TemplateParam("actionGroupId", request.ActionGroupId),
            ],
            [new Param("skipResourceInUseCheck", request.SkipResourceInUseCheck)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAgentActionGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent Action Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentActionGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentActionGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about an action group for an agent.
    /// </remarks>
    public Task<GetAgentActionGroupResponse> GetAgentActionGroup(GetAgentActionGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/actiongroups/{actionGroupId}/"),
            [
                new TemplateParam("agentId", request.AgentId),
                new TemplateParam("agentVersion", request.AgentVersion),
                new TemplateParam("actionGroupId", request.ActionGroupId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentActionGroupResponse>(),
            GetAgentActionGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Action Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentActionGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentActionGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the action groups for an agent and information about each one.
    /// </remarks>
    public Task<ListAgentActionGroupsResponse> ListAgentActionGroups(ListAgentActionGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/agents/{agentId}/agentversions/{agentVersion}/actiongroups/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentVersion", request.AgentVersion)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAgentActionGroupsResponse>(),
            ListAgentActionGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Agent Action Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAgentActionGroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAgentActionGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration for an action group for an agent.
    /// </remarks>
    public Task<UpdateAgentActionGroupResponse> UpdateAgentActionGroup(UpdateAgentActionGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/actiongroups/{actionGroupId}/"),
            [
                new TemplateParam("agentId", request.AgentId),
                new TemplateParam("agentVersion", request.AgentVersion),
                new TemplateParam("actionGroupId", request.ActionGroupId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAgentActionGroupResponse>(),
            UpdateAgentActionGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
