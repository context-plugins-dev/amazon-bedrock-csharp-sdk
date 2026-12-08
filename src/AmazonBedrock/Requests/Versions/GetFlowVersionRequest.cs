using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the GetFlowVersion operation.
/// </summary>
public sealed record GetFlowVersionRequest
{
    /// <summary>
    /// The unique identifier of the flow for which to get information.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The version of the flow for which to get information.
    /// </summary>
    public required string FlowVersion { get; init; }

    /// <summary>
    /// Controls the scope of data returned. Set to METADATA_ONLY to return only resource metadata. Set to ALL_DATA or omit this field to return the full response.
    /// </summary>
    public IncludedData? IncludedData { get; init; }
}
