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
using AmazonBedrock.Requests.CodeInterpreters;

namespace AmazonBedrock.Api;

public sealed class CodeInterpreters
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CodeInterpreters(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Code Interpreter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCodeInterpreterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCodeInterpreterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a custom code interpreter.
    /// </remarks>
    public Task<CreateCodeInterpreterResponse> CreateCodeInterpreter(CreateCodeInterpreterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/code-interpreters"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCodeInterpreterResponse>(),
            CreateCodeInterpreterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Code Interpreter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteCodeInterpreterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCodeInterpreterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a custom code interpreter.
    /// </remarks>
    public Task<DeleteCodeInterpreterResponse> DeleteCodeInterpreter(DeleteCodeInterpreterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/code-interpreters/{codeInterpreterId}"),
            [new TemplateParam("codeInterpreterId", request.CodeInterpreterId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteCodeInterpreterResponse>(),
            DeleteCodeInterpreterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Code Interpreter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCodeInterpreterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCodeInterpreterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a custom code interpreter.
    /// </remarks>
    public Task<GetCodeInterpreterResponse> GetCodeInterpreter(GetCodeInterpreterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/code-interpreters/{codeInterpreterId}"),
            [new TemplateParam("codeInterpreterId", request.CodeInterpreterId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCodeInterpreterResponse>(),
            GetCodeInterpreterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Code Interpreters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCodeInterpretersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCodeInterpretersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all custom code interpreters in your account.
    /// </remarks>
    public Task<ListCodeInterpretersResponse> ListCodeInterpreters(ListCodeInterpretersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/code-interpreters"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("type", request.Type),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListCodeInterpretersResponse>(),
            ListCodeInterpretersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
