using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Flows;

/// <summary>
/// The inputs of the ValidateFlowDefinition operation.
/// </summary>
public sealed record ValidateFlowDefinitionRequest
{
    public LoopFlowNodeConfiguration? Body { get; init; }
}
