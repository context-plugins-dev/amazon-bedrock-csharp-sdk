using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Aliases;

/// <summary>
/// The inputs of the CreateFlowAlias operation.
/// </summary>
public sealed record CreateFlowAliasRequest
{
    /// <summary>
    /// The unique identifier of the flow for which to create an alias.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    public FlowsAliasesRequest? Body { get; init; }
}
