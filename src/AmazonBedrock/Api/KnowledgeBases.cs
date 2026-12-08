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
using AmazonBedrock.Requests.KnowledgeBases;

namespace AmazonBedrock.Api;

public sealed class KnowledgeBases
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal KnowledgeBases(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Agent Knowledge Base
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateAgentKnowledgeBaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateAgentKnowledgeBaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a knowledge base with an agent. If a knowledge base is associated and its indexState is set to Enabled, the agent queries the knowledge base for information to augment its response to the user.
    /// </remarks>
    public Task<AssociateAgentKnowledgeBaseResponse> AssociateAgentKnowledgeBase(AssociateAgentKnowledgeBaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/knowledgebases/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentVersion", request.AgentVersion)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateAgentKnowledgeBaseResponse>(),
            AssociateAgentKnowledgeBaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Knowledge Base
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateKnowledgeBaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateKnowledgeBaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a knowledge base. A knowledge base contains your data sources so that Large Language Models (LLMs) can use your data. To create a knowledge base, you must first set up your data sources and configure a supported vector store. For more information, see Set up a knowledge base. To create a managed knowledge base, provide a managedKnowledgeBaseConfiguration during creation. For more information, see Build a managed knowledge base. Provide the name and an optional description. Provide the Amazon Resource Name (ARN) with permissions to create a knowledge base in the roleArn field. For managed knowledge bases, set embeddingModelType to MANAGED to use the service-managed embedding model, or CUSTOM with an embeddingModelArn to use your own. To use your own KMS key for encryption, provide the ARN in serverSideEncryptionConfiguration. No vector store configuration is required for managed knowledge bases. For self-managed knowledge bases, provide the embedding model to use in the embeddingModelArn field in the knowledgeBaseConfiguration object. For self-managed knowledge bases, provide the configuration for your vector store in the storageConfiguration object. For an Amazon OpenSearch
    /// </remarks>
    public Task<CreateKnowledgeBaseResponse> CreateKnowledgeBase(CreateKnowledgeBaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/knowledgebases/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateKnowledgeBaseResponse>(),
            CreateKnowledgeBaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Knowledge Base
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteKnowledgeBaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteKnowledgeBaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a knowledge base. Before deleting a knowledge base, you should disassociate the knowledge base from any agents that it is associated with by making a DisassociateAgentKnowledgeBase request.
    /// </remarks>
    public Task<DeleteKnowledgeBaseResponse> DeleteKnowledgeBase(DeleteKnowledgeBaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/knowledgebases/{knowledgeBaseId}"),
            [new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteKnowledgeBaseResponse>(),
            DeleteKnowledgeBaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Agent Knowledge Base
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateAgentKnowledgeBaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a knowledge base from an agent.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateAgentKnowledgeBase(DisassociateAgentKnowledgeBaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/knowledgebases/{knowledgeBaseId}/"),
            [
                new TemplateParam("agentId", request.AgentId),
                new TemplateParam("agentVersion", request.AgentVersion),
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateAgentKnowledgeBaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Agent Knowledge Base
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAgentKnowledgeBaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentKnowledgeBaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a knowledge base associated with an agent.
    /// </remarks>
    public Task<GetAgentKnowledgeBaseResponse> GetAgentKnowledgeBase(GetAgentKnowledgeBaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/knowledgebases/{knowledgeBaseId}/"),
            [
                new TemplateParam("agentId", request.AgentId),
                new TemplateParam("agentVersion", request.AgentVersion),
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAgentKnowledgeBaseResponse>(),
            GetAgentKnowledgeBaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Knowledge Base
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetKnowledgeBaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetKnowledgeBaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a knowledge base.
    /// </remarks>
    public Task<GetKnowledgeBaseResponse> GetKnowledgeBase(GetKnowledgeBaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/knowledgebases/{knowledgeBaseId}"),
            [new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetKnowledgeBaseResponse>(),
            GetKnowledgeBaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Knowledge Bases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentKnowledgeBasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentKnowledgeBasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists knowledge bases associated with an agent and information about each one.
    /// </remarks>
    public Task<ListAgentKnowledgeBasesResponse> ListAgentKnowledgeBases(ListAgentKnowledgeBasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/knowledgebases/"),
            [new TemplateParam("agentId", request.AgentId), new TemplateParam("agentVersion", request.AgentVersion)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListAgentKnowledgeBasesResponse>(),
            ListAgentKnowledgeBasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Knowledge Bases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListKnowledgeBasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListKnowledgeBasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the knowledge bases in an account. The list also includesinformation about each knowledge base.
    /// </remarks>
    public Task<ListKnowledgeBasesResponse> ListKnowledgeBases(ListKnowledgeBasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/knowledgebases/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListKnowledgeBasesResponse>(),
            ListKnowledgeBasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Agent Knowledge Base
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAgentKnowledgeBaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAgentKnowledgeBaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration for a knowledge base that has been associated with an agent.
    /// </remarks>
    public Task<UpdateAgentKnowledgeBaseResponse> UpdateAgentKnowledgeBase(UpdateAgentKnowledgeBaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi(
                "/agents/{agentId}/agentversions/{agentVersion}/knowledgebases/{knowledgeBaseId}/"),
            [
                new TemplateParam("agentId", request.AgentId),
                new TemplateParam("agentVersion", request.AgentVersion),
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAgentKnowledgeBaseResponse>(),
            UpdateAgentKnowledgeBaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Knowledge Base
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateKnowledgeBaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateKnowledgeBaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration of a knowledge base with the fields that you specify. Because all fields will be overwritten, you must include the same values for fields that you want to keep the same. You can change the following fields: name description roleArn You can't change the knowledgeBaseConfiguration or storageConfiguration fields, so you must specify the same configurations as when you created the knowledge base. You can send a GetKnowledgeBase request and copy the same configurations.
    /// </remarks>
    public Task<UpdateKnowledgeBaseResponse> UpdateKnowledgeBase(UpdateKnowledgeBaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/knowledgebases/{knowledgeBaseId}"),
            [new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateKnowledgeBaseResponse>(),
            UpdateKnowledgeBaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
