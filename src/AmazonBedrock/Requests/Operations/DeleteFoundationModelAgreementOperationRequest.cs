using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the DeleteFoundationModelAgreement operation.
/// </summary>
public sealed record DeleteFoundationModelAgreementOperationRequest
{
    public DeleteFoundationModelAgreementRequest? Body { get; init; }
}
