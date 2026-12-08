using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Connectors;

/// <summary>
/// The inputs of the CreatePaymentConnector operation.
/// </summary>
public sealed record CreatePaymentConnectorRequest
{
    /// <summary>
    /// The unique identifier of the payment manager to create the connector for.
    /// </summary>
    public required string PaymentManagerId { get; init; }

    public PaymentsManagersConnectorsRequest? Body { get; init; }
}
