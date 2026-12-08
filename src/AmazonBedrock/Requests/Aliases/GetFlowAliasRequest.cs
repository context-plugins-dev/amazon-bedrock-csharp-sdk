namespace AmazonBedrock.Requests.Aliases;

/// <summary>
/// The inputs of the GetFlowAlias operation.
/// </summary>
public sealed record GetFlowAliasRequest
{
    /// <summary>
    /// The unique identifier of the flow that the alias belongs to.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the alias for which to retrieve information.
    /// </summary>
    public required string AliasIdentifier { get; init; }
}
