namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the GetPaymentManager operation.
/// </summary>
public sealed record GetPaymentManagerRequest
{
    /// <summary>
    /// The unique identifier of the payment manager to retrieve.
    /// </summary>
    public required string PaymentManagerId { get; init; }
}
