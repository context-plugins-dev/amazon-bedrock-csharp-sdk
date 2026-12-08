using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the UpdatePaymentManager operation.
/// </summary>
public sealed record UpdatePaymentManagerRequest
{
    /// <summary>
    /// The unique identifier of the payment manager to update.
    /// </summary>
    public required string PaymentManagerId { get; init; }

    public PaymentsManagersRequestUpdatePaymentManager? Body { get; init; }
}
