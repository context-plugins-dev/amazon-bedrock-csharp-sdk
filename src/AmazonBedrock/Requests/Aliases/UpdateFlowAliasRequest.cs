using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Aliases;

/// <summary>
/// The inputs of the UpdateFlowAlias operation.
/// </summary>
public sealed record UpdateFlowAliasRequest
{
    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the alias.
    /// </summary>
    public required string AliasIdentifier { get; init; }

    public FlowsAliasesRequestUpdateFlowAlias? Body { get; init; }
}
