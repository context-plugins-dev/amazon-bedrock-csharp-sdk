using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Connectors;

/// <summary>
/// The inputs of the UpdatePaymentConnector operation.
/// </summary>
public sealed record UpdatePaymentConnectorRequest
{
    /// <summary>
    /// The unique identifier of the parent payment manager.
    /// </summary>
    public required string PaymentManagerId { get; init; }

    /// <summary>
    /// The unique identifier of the payment connector to update.
    /// </summary>
    public required string PaymentConnectorId { get; init; }

    public PaymentsManagersConnectorsRequestUpdatePaymentConnector? Body { get; init; }
}
