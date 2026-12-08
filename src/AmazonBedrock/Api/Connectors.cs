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
using AmazonBedrock.Requests.Connectors;

namespace AmazonBedrock.Api;

public sealed class Connectors
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Connectors(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Payment Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePaymentConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePaymentConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new payment connector for a payment manager. A payment connector integrates with a supported payment provider to enable payment processing capabilities.
    /// </remarks>
    public Task<CreatePaymentConnectorResponse> CreatePaymentConnector(CreatePaymentConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/payments/managers/{paymentManagerId}/connectors"),
            [new TemplateParam("paymentManagerId", request.PaymentManagerId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePaymentConnectorResponse>(),
            CreatePaymentConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Payment Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeletePaymentConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePaymentConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a payment connector.
    /// </remarks>
    public Task<DeletePaymentConnectorResponse> DeletePaymentConnector(DeletePaymentConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/payments/managers/{paymentManagerId}/connectors/{paymentConnectorId}"),
            [
                new TemplateParam("paymentManagerId", request.PaymentManagerId),
                new TemplateParam("paymentConnectorId", request.PaymentConnectorId),
            ],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePaymentConnectorResponse>(),
            DeletePaymentConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Payment Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPaymentConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific payment connector.
    /// </remarks>
    public Task<GetPaymentConnectorResponse> GetPaymentConnector(GetPaymentConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/payments/managers/{paymentManagerId}/connectors/{paymentConnectorId}"),
            [
                new TemplateParam("paymentManagerId", request.PaymentManagerId),
                new TemplateParam("paymentConnectorId", request.PaymentConnectorId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPaymentConnectorResponse>(),
            GetPaymentConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Payment Connector
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdatePaymentConnectorResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePaymentConnectorError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing payment connector. This operation uses PATCH semantics, so you only need to specify the fields you want to change.
    /// </remarks>
    public Task<UpdatePaymentConnectorResponse> UpdatePaymentConnector(UpdatePaymentConnectorRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/payments/managers/{paymentManagerId}/connectors/{paymentConnectorId}"),
            [
                new TemplateParam("paymentManagerId", request.PaymentManagerId),
                new TemplateParam("paymentConnectorId", request.PaymentConnectorId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePaymentConnectorResponse>(),
            UpdatePaymentConnectorError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
