namespace AmazonBedrock.Requests.Aliases;

/// <summary>
/// The inputs of the DeleteFlowAlias operation.
/// </summary>
public sealed record DeleteFlowAliasRequest
{
    /// <summary>
    /// The unique identifier of the flow that the alias belongs to.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the alias to be deleted.
    /// </summary>
    public required string AliasIdentifier { get; init; }
}
