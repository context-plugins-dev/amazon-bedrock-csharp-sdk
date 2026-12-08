using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Flows;

/// <summary>
/// The inputs of the GetFlow operation.
/// </summary>
public sealed record GetFlowRequest
{
    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// Controls the scope of data returned. Set to METADATA_ONLY to return only resource metadata. Set to ALL_DATA or omit this field to return the full response.
    /// </summary>
    public IncludedData? IncludedData { get; init; }
}
