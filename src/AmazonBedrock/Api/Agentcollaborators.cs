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
using AmazonBedrock.Requests.Agentcollaborators;

namespace AmazonBedrock.Api;

public sealed class Agentcollaborators
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Agentcollaborators(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Agent Collaborator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateAgentCollaboratorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateAgentCollaboratorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Makes an agent a collaborator for another agent.
    /// </remarks>
    public Task<AssociateAgentCollaboratorResponse> AssociateAgentCollaborator(AssociateAgentCollaboratorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/agentcollaborators/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentVersion", request.AgentVersion)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateAgentCollaboratorResponse>(),
            AssociateAgentCollaboratorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Agent Collaborator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateAgentCollaboratorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates an agent collaborator.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateAgentCollaborator(DisassociateAgentCollaboratorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/agentcollaborators/{collaboratorId}/"),
            [
                new TemplateParam("agentId", request.AgentId),
                new TemplateParam("agentVersion", request.AgentVersion),
                new TemplateParam("collaboratorId", request.CollaboratorId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateAgentCollaboratorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent Collaborator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentCollaboratorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentCollaboratorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an agent's collaborator.
    /// </remarks>
    public Task<GetAgentCollaboratorResponse> GetAgentCollaborator(GetAgentCollaboratorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/agentcollaborators/{collaboratorId}/"),
            [
                new TemplateParam("agentId", request.AgentId),
                new TemplateParam("agentVersion", request.AgentVersion),
                new TemplateParam("collaboratorId", request.CollaboratorId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentCollaboratorResponse>(),
            GetAgentCollaboratorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Collaborators
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentCollaboratorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentCollaboratorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of an agent's collaborators.
    /// </remarks>
    public Task<ListAgentCollaboratorsResponse> ListAgentCollaborators(ListAgentCollaboratorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/agentcollaborators/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentVersion", request.AgentVersion)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAgentCollaboratorsResponse>(),
            ListAgentCollaboratorsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Agent Collaborator
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAgentCollaboratorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAgentCollaboratorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an agent's collaborator.
    /// </remarks>
    public Task<UpdateAgentCollaboratorResponse> UpdateAgentCollaborator(UpdateAgentCollaboratorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/agentcollaborators/{collaboratorId}/"),
            [
                new TemplateParam("agentId", request.AgentId),
                new TemplateParam("agentVersion", request.AgentVersion),
                new TemplateParam("collaboratorId", request.CollaboratorId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAgentCollaboratorResponse>(),
            UpdateAgentCollaboratorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
