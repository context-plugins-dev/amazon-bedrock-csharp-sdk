using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the InvokeModelWithBidirectionalStream operation.
/// </summary>
public sealed record InvokeModelWithBidirectionalStreamRequest
{
    /// <summary>
    /// The model ID or ARN of the model ID to use. Currently, only amazon.nova-sonic-v1:0 is supported.
    /// </summary>
    public required string ModelId { get; init; }

    public InvokeModelWithBidirectionalStreamInput? Body { get; init; }
}
