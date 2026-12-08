using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Payments;

/// <summary>
/// The inputs of the CreatePaymentManager operation.
/// </summary>
public sealed record CreatePaymentManagerRequest
{
    public PaymentsManagersRequest? Body { get; init; }
}
