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
using AmazonBedrock.Requests.Records;

namespace AmazonBedrock.Api;

public sealed class Records
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Records(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Registry Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRegistryRecordResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRegistryRecordError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new registry record within the specified registry. A registry record represents an individual AI resource's metadata in the registry. This could be an MCP server (and associated tools), A2A agent, agent skill, or a custom resource with a custom schema. The record is processed asynchronously and returns HTTP 202 Accepted.
    /// </remarks>
    public Task<CreateRegistryRecordResponse> CreateRegistryRecord(CreateRegistryRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries/{registryId}/records"),
            [new TemplateParam("registryId", request.RegistryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRegistryRecordResponse>(),
            CreateRegistryRecordError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Registry Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRegistryRecordError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a registry record. The record's status transitions to DELETING and the record is removed asynchronously.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteRegistryRecord(DeleteRegistryRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries/{registryId}/records/{recordId}"),
            [new TemplateParam("registryId", request.RegistryId), new TemplateParam("recordId", request.RecordId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteRegistryRecordError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Registry Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRegistryRecordResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRegistryRecordError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific registry record.
    /// </remarks>
    public Task<GetRegistryRecordResponse> GetRegistryRecord(GetRegistryRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries/{registryId}/records/{recordId}"),
            [new TemplateParam("registryId", request.RegistryId), new TemplateParam("recordId", request.RecordId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRegistryRecordResponse>(),
            GetRegistryRecordError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Registry Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRegistryRecordsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRegistryRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists registry records within a registry. You can optionally filter results using the name, status, and descriptorType parameters. When multiple filters are specified, they are combined using AND logic.
    /// </remarks>
    public Task<ListRegistryRecordsResponse> ListRegistryRecords(ListRegistryRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries/{registryId}/records"),
            [new TemplateParam("registryId", request.RegistryId)],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("name", request.Name),
                new Param("status", request.Status),
                new Param("descriptorType", request.DescriptorType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRegistryRecordsResponse>(),
            ListRegistryRecordsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Registry Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRegistryRecordResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRegistryRecordError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing registry record. This operation uses PATCH semantics, so you only need to specify the fields you want to change. The update is processed asynchronously and returns HTTP 202 Accepted.
    /// </remarks>
    public Task<UpdateRegistryRecordResponse> UpdateRegistryRecord(UpdateRegistryRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries/{registryId}/records/{recordId}"),
            [new TemplateParam("registryId", request.RegistryId), new TemplateParam("recordId", request.RecordId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRegistryRecordResponse>(),
            UpdateRegistryRecordError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
