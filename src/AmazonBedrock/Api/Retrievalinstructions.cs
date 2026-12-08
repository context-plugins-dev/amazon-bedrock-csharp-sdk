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
using AmazonBedrock.Requests.Retrievalinstructions;

namespace AmazonBedrock.Api;

public sealed class Retrievalinstructions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Retrievalinstructions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Retrieval Instruction
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRetrievalInstructionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRetrievalInstructionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new retrieval instruction. The retrieval instruction is usable once its status becomes ACTIVE. Use GetRetrievalInstruction to check whether it is ready.
    /// </remarks>
    public Task<CreateRetrievalInstructionResponse> CreateRetrievalInstruction(CreateRetrievalInstructionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/retrievalinstructions/"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRetrievalInstructionResponse>(),
            CreateRetrievalInstructionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Retrieval Instruction
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteRetrievalInstructionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRetrievalInstructionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a retrieval instruction or a single version of it. Omit retrievalInstructionVersion to delete the retrieval instruction itself; the service rejects that request with ConflictException while the retrieval instruction has versions or while lastTransitionStatus is CREATING or UPDATING. Specify retrievalInstructionVersion to delete only that version; the retrieval instruction and its other versions are unaffected.
    /// </remarks>
    public Task<DeleteRetrievalInstructionResponse> DeleteRetrievalInstruction(DeleteRetrievalInstructionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/retrievalinstructions/{retrievalInstructionId}"),
            [new TemplateParam("retrievalInstructionId", request.RetrievalInstructionId)],
            [new Param("retrievalInstructionVersion", request.RetrievalInstructionVersion)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRetrievalInstructionResponse>(),
            DeleteRetrievalInstructionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Retrieval Instruction
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRetrievalInstructionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRetrievalInstructionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a retrieval instruction. Also used to poll the terminal reporting of an asynchronous create or update.
    /// </remarks>
    public Task<GetRetrievalInstructionResponse> GetRetrievalInstruction(GetRetrievalInstructionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/retrievalinstructions/{retrievalInstructionId}"),
            [new TemplateParam("retrievalInstructionId", request.RetrievalInstructionId)],
            [new Param("retrievalInstructionVersion", request.RetrievalInstructionVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRetrievalInstructionResponse>(),
            GetRetrievalInstructionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Retrieval Instructions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRetrievalInstructionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRetrievalInstructionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the retrieval instructions in the caller's account. Results are paginated. Use the nextToken parameter to retrieve additional results.
    /// </remarks>
    public Task<ListRetrievalInstructionsResponse> ListRetrievalInstructions(ListRetrievalInstructionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/retrievalinstructions/"),
            [],
            [
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRetrievalInstructionsResponse>(),
            ListRetrievalInstructionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Retrieval Instruction
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRetrievalInstructionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRetrievalInstructionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the content of a retrieval instruction. The update is processed asynchronously; the stored content is a candidate until content review passes, and the served content does not change while the update is in flight. The service rejects the request with ConflictException while lastTransitionStatus is CREATING or UPDATING.
    /// </remarks>
    public Task<UpdateRetrievalInstructionResponse> UpdateRetrievalInstruction(UpdateRetrievalInstructionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/retrievalinstructions/{retrievalInstructionId}"),
            [new TemplateParam("retrievalInstructionId", request.RetrievalInstructionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRetrievalInstructionResponse>(),
            UpdateRetrievalInstructionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
