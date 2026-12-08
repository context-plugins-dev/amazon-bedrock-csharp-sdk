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
using AmazonBedrock.Requests.Payments;

namespace AmazonBedrock.Api;

public sealed class Payments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Payments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Payment Instrument
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePaymentInstrumentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePaymentInstrumentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new payment instrument for a connector.
    /// </remarks>
    public Task<CreatePaymentInstrumentResponse> CreatePaymentInstrument(CreatePaymentInstrumentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/createPaymentInstrument"),
            [],
            [],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-User-Id",
                    request.XAmznBedrockAgentCorePaymentsUserId),
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-Agent-Name",
                    request.XAmznBedrockAgentCorePaymentsAgentName),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePaymentInstrumentResponse>(),
            CreatePaymentInstrumentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Payment Manager
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePaymentManagerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePaymentManagerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new payment manager in your Amazon Web Services account. A payment manager serves as the top-level resource for managing payment processing capabilities, including payment connectors that integrate with supported payment providers. If you specify CUSTOM_JWT as the authorizerType, you must provide an authorizerConfiguration.
    /// </remarks>
    public Task<CreatePaymentManagerResponse> CreatePaymentManager(CreatePaymentManagerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/payments/managers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePaymentManagerResponse>(),
            CreatePaymentManagerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Payment Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePaymentSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePaymentSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new payment session.
    /// </remarks>
    public Task<CreatePaymentSessionResponse> CreatePaymentSession(CreatePaymentSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/createPaymentSession"),
            [],
            [],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-User-Id",
                    request.XAmznBedrockAgentCorePaymentsUserId),
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-Agent-Name",
                    request.XAmznBedrockAgentCorePaymentsAgentName),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePaymentSessionResponse>(),
            CreatePaymentSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Payment Instrument
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeletePaymentInstrumentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePaymentInstrumentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a payment instrument. This is a soft delete operation that preserves the record for audit and compliance purposes.
    /// </remarks>
    public Task<DeletePaymentInstrumentResponse> DeletePaymentInstrument(DeletePaymentInstrumentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/deletePaymentInstrument"),
            [],
            [],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-User-Id",
                    request.XAmznBedrockAgentCorePaymentsUserId),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeletePaymentInstrumentResponse>(),
            DeletePaymentInstrumentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Payment Manager
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeletePaymentManagerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePaymentManagerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a payment manager. All payment connectors associated with the payment manager must be deleted before the payment manager can be deleted. This operation initiates the deletion process asynchronously.
    /// </remarks>
    public Task<DeletePaymentManagerResponse> DeletePaymentManager(DeletePaymentManagerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/payments/managers/{paymentManagerId}"),
            [new TemplateParam("paymentManagerId", request.PaymentManagerId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePaymentManagerResponse>(),
            DeletePaymentManagerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Payment Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeletePaymentSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePaymentSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a payment session. This permanently removes the payment session record.
    /// </remarks>
    public Task<DeletePaymentSessionResponse> DeletePaymentSession(DeletePaymentSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/deletePaymentSession"),
            [],
            [],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-User-Id",
                    request.XAmznBedrockAgentCorePaymentsUserId),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeletePaymentSessionResponse>(),
            DeletePaymentSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Payment Instrument
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPaymentInstrumentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentInstrumentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a payment instrument by ID.
    /// </remarks>
    public Task<GetPaymentInstrumentResponse> GetPaymentInstrument(GetPaymentInstrumentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/getPaymentInstrument"),
            [],
            [],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-User-Id",
                    request.XAmznBedrockAgentCorePaymentsUserId),
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-Agent-Name",
                    request.XAmznBedrockAgentCorePaymentsAgentName),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetPaymentInstrumentResponse>(),
            GetPaymentInstrumentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Payment Instrument Balance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPaymentInstrumentBalanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentInstrumentBalanceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the balance of a payment instrument.
    /// </remarks>
    public Task<GetPaymentInstrumentBalanceResponse> GetPaymentInstrumentBalance(GetPaymentInstrumentBalanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/getPaymentInstrumentBalance"),
            [],
            [],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-User-Id",
                    request.XAmznBedrockAgentCorePaymentsUserId),
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-Agent-Name",
                    request.XAmznBedrockAgentCorePaymentsAgentName),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetPaymentInstrumentBalanceResponse>(),
            GetPaymentInstrumentBalanceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Payment Manager
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPaymentManagerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentManagerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific payment manager.
    /// </remarks>
    public Task<GetPaymentManagerResponse> GetPaymentManager(GetPaymentManagerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/payments/managers/{paymentManagerId}"),
            [new TemplateParam("paymentManagerId", request.PaymentManagerId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPaymentManagerResponse>(),
            GetPaymentManagerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Payment Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPaymentSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a payment session.
    /// </remarks>
    public Task<GetPaymentSessionResponse> GetPaymentSession(GetPaymentSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/getPaymentSession"),
            [],
            [],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-User-Id",
                    request.XAmznBedrockAgentCorePaymentsUserId),
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-Agent-Name",
                    request.XAmznBedrockAgentCorePaymentsAgentName),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetPaymentSessionResponse>(),
            GetPaymentSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Payment Instruments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPaymentInstrumentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPaymentInstrumentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List payment instruments for a manager.
    /// </remarks>
    public Task<ListPaymentInstrumentsResponse> ListPaymentInstruments(ListPaymentInstrumentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/listPaymentInstruments"),
            [],
            [],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-User-Id",
                    request.XAmznBedrockAgentCorePaymentsUserId),
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-Agent-Name",
                    request.XAmznBedrockAgentCorePaymentsAgentName),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListPaymentInstrumentsResponse>(),
            ListPaymentInstrumentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Payment Managers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPaymentManagersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPaymentManagersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all payment managers in the account.
    /// </remarks>
    public Task<ListPaymentManagersResponse> ListPaymentManagers(ListPaymentManagersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/payments/managers-list"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListPaymentManagersResponse>(),
            ListPaymentManagersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Payment Sessions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPaymentSessionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPaymentSessionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List payment sessions.
    /// </remarks>
    public Task<ListPaymentSessionsResponse> ListPaymentSessions(ListPaymentSessionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/listPaymentSessions"),
            [],
            [],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-User-Id",
                    request.XAmznBedrockAgentCorePaymentsUserId),
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-Agent-Name",
                    request.XAmznBedrockAgentCorePaymentsAgentName),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListPaymentSessionsResponse>(),
            ListPaymentSessionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Process Payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProcessPaymentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ProcessPaymentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Processes a payment using a payment instrument within a payment session.
    /// </remarks>
    public Task<ProcessPaymentResponse> ProcessPayment(ProcessPaymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/processPayment"),
            [],
            [],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-User-Id",
                    request.XAmznBedrockAgentCorePaymentsUserId),
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Payments-Agent-Name",
                    request.XAmznBedrockAgentCorePaymentsAgentName),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ProcessPaymentResponse>(),
            ProcessPaymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Payment Manager
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdatePaymentManagerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePaymentManagerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing payment manager. This operation uses PATCH semantics, so you only need to specify the fields you want to change.
    /// </remarks>
    public Task<UpdatePaymentManagerResponse> UpdatePaymentManager(UpdatePaymentManagerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/payments/managers/{paymentManagerId}"),
            [new TemplateParam("paymentManagerId", request.PaymentManagerId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePaymentManagerResponse>(),
            UpdatePaymentManagerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
