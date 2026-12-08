namespace AmazonBedrock.Requests.Connectors;

/// <summary>
/// The inputs of the GetPaymentConnector operation.
/// </summary>
public sealed record GetPaymentConnectorRequest
{
    /// <summary>
    /// The unique identifier of the parent payment manager.
    /// </summary>
    public required string PaymentManagerId { get; init; }

    /// <summary>
    /// The unique identifier of the payment connector to retrieve.
    /// </summary>
    public required string PaymentConnectorId { get; init; }
}
