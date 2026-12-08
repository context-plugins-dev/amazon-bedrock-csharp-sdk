using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the PutUseCaseForModelAccess operation.
/// </summary>
public sealed record PutUseCaseForModelAccessRequest
{
    public UseCaseForModelAccessRequest? Body { get; init; }
}
