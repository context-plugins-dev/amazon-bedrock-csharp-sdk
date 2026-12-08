using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the CreateFoundationModelAgreement operation.
/// </summary>
public sealed record CreateFoundationModelAgreementOperationRequest
{
    public CreateFoundationModelAgreementRequest? Body { get; init; }
}
