using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Runtimes;

/// <summary>
/// The inputs of the CreateAgentRuntime operation.
/// </summary>
public sealed record CreateAgentRuntimeRequest
{
    public RuntimesRequest? Body { get; init; }
}
