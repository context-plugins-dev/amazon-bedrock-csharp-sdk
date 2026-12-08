using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.AbTests;

/// <summary>
/// The inputs of the CreateAbTest operation.
/// </summary>
public sealed record CreateAbTestRequest
{
    public AbTestsRequest? Body { get; init; }
}
