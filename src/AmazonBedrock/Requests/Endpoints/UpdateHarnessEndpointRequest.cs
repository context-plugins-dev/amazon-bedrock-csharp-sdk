using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Endpoints;

/// <summary>
/// The inputs of the UpdateHarnessEndpoint operation.
/// </summary>
public sealed record UpdateHarnessEndpointRequest
{
    /// <summary>
    /// The ID of the harness that the endpoint belongs to.
    /// </summary>
    public required string HarnessId { get; init; }

    /// <summary>
    /// The name of the endpoint to update.
    /// </summary>
    public required string EndpointName { get; init; }

    public HarnessesEndpointsRequestUpdateHarnessEndpoint? Body { get; init; }
}
