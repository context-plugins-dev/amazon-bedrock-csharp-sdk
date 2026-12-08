using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Endpoints;

/// <summary>
/// The inputs of the CreateHarnessEndpoint operation.
/// </summary>
public sealed record CreateHarnessEndpointRequest
{
    /// <summary>
    /// The ID of the harness to create an endpoint for.
    /// </summary>
    public required string HarnessId { get; init; }

    public HarnessesEndpointsRequest? Body { get; init; }
}
