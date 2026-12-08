using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the RotatePaymentConnectorCredentials operation.
/// </summary>
public sealed record RotatePaymentConnectorCredentialsRequest
{
    /// <summary>
    /// The unique identifier of the parent payment manager.
    /// </summary>
    public required string PaymentManagerId { get; init; }

    /// <summary>
    /// The unique identifier of the payment connector whose credentials you want to rotate.
    /// </summary>
    public required string PaymentConnectorId { get; init; }

    public PaymentsManagersConnectorsRotateCredentialsRequest? Body { get; init; }
}
