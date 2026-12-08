namespace AmazonBedrock.Requests.Connectors;

/// <summary>
/// The inputs of the DeletePaymentConnector operation.
/// </summary>
public sealed record DeletePaymentConnectorRequest
{
    /// <summary>
    /// The unique identifier of the parent payment manager.
    /// </summary>
    public required string PaymentManagerId { get; init; }

    /// <summary>
    /// The unique identifier of the payment connector to delete.
    /// </summary>
    public required string PaymentConnectorId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If you don't specify this field, a value is randomly generated for you. If this token matches a previous request, the service ignores the request, but doesn't return an error. For more information, see Ensuring idempotency.
    /// </summary>
    public string? ClientToken { get; init; }
}
