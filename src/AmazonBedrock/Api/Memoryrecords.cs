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
using AmazonBedrock.Requests.Memoryrecords;

namespace AmazonBedrock.Api;

public sealed class Memoryrecords
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Memoryrecords(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Create Memory Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchCreateMemoryRecordsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchCreateMemoryRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates multiple memory records in a single batch operation for the specified memory with custom content.
    /// </remarks>
    public Task<BatchCreateMemoryRecordsOutput> BatchCreateMemoryRecords(BatchCreateMemoryRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/memoryRecords/batchCreate"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchCreateMemoryRecordsOutput>(),
            BatchCreateMemoryRecordsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Memory Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDeleteMemoryRecordsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDeleteMemoryRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes multiple memory records in a single batch operation from the specified memory.
    /// </remarks>
    public Task<BatchDeleteMemoryRecordsOutput> BatchDeleteMemoryRecords(BatchDeleteMemoryRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/memoryRecords/batchDelete"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteMemoryRecordsOutput>(),
            BatchDeleteMemoryRecordsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Update Memory Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchUpdateMemoryRecordsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchUpdateMemoryRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates multiple memory records with custom content in a single batch operation within the specified memory.
    /// </remarks>
    public Task<BatchUpdateMemoryRecordsOutput> BatchUpdateMemoryRecords(BatchUpdateMemoryRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/memoryRecords/batchUpdate"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchUpdateMemoryRecordsOutput>(),
            BatchUpdateMemoryRecordsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Memory Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteMemoryRecordOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMemoryRecordError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a memory record from an AgentCore Memory resource. When you delete a memory record, it is permanently removed. To use this operation, you must have the bedrock-agentcore:DeleteMemoryRecord permission.
    /// </remarks>
    public Task<DeleteMemoryRecordOutput> DeleteMemoryRecord(DeleteMemoryRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/memoryRecords/{memoryRecordId}"),
            [
                new TemplateParam("memoryId", request.MemoryId),
                new TemplateParam("memoryRecordId", request.MemoryRecordId),
            ],
            [new Param("namespace", request.Namespace)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteMemoryRecordOutput>(),
            DeleteMemoryRecordError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Memory Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMemoryRecordOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMemoryRecordError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a specific memory record from an AgentCore Memory resource. To use this operation, you must have the bedrock-agentcore:GetMemoryRecord permission.
    /// </remarks>
    public Task<GetMemoryRecordOutput> GetMemoryRecord(GetMemoryRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/memoryRecord/{memoryRecordId}"),
            [
                new TemplateParam("memoryId", request.MemoryId),
                new TemplateParam("memoryRecordId", request.MemoryRecordId),
            ],
            [new Param("namespace", request.Namespace)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMemoryRecordOutput>(),
            GetMemoryRecordError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Memory Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMemoryRecordsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMemoryRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists memory records in an AgentCore Memory resource based on specified criteria. We recommend using pagination to ensure that the operation returns quickly and successfully. To use this operation, you must have the bedrock-agentcore:ListMemoryRecords permission.
    /// </remarks>
    public Task<ListMemoryRecordsOutput> ListMemoryRecords(ListMemoryRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/memoryRecords"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListMemoryRecordsOutput>(),
            ListMemoryRecordsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
