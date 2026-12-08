using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the CreateModelInvocationJob operation.
/// </summary>
public sealed record CreateModelInvocationJobRequest
{
    public ModelInvocationJobRequest? Body { get; init; }
}
