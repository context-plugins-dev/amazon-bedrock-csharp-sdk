using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The schema type declared at create time. Immutable after creation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SchemaTypeGetDatasetResponse>))]
public sealed class SchemaTypeGetDatasetResponse : OpenStringEnum<SchemaTypeGetDatasetResponse>
{
    private SchemaTypeGetDatasetResponse(string value) : base(value)
    {
    }

    public static readonly SchemaTypeGetDatasetResponse AgentcoreEvaluationPredefinedV1 = new(
        "AGENTCORE_EVALUATION_PREDEFINED_V1");

    public static readonly SchemaTypeGetDatasetResponse AgentcoreEvaluationSimulatedV1 = new(
        "AGENTCORE_EVALUATION_SIMULATED_V1");

    public static readonly SchemaTypeGetDatasetResponse ThirdPartyEvaluationV1 = new("THIRD_PARTY_EVALUATION_V1");

    public TResult Match<TResult>(Func<TResult> onAgentcoreEvaluationPredefinedV1,
        Func<TResult> onAgentcoreEvaluationSimulatedV1,
        Func<TResult> onThirdPartyEvaluationV1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AgentcoreEvaluationPredefinedV1 => onAgentcoreEvaluationPredefinedV1(),
            _ when this == AgentcoreEvaluationSimulatedV1 => onAgentcoreEvaluationSimulatedV1(),
            _ when this == ThirdPartyEvaluationV1 => onThirdPartyEvaluationV1(),
            _ => otherwise(Value)
        };

    public void Match(Action onAgentcoreEvaluationPredefinedV1,
        Action onAgentcoreEvaluationSimulatedV1,
        Action onThirdPartyEvaluationV1,
        Action<string> otherwise)
    {
        if (this == AgentcoreEvaluationPredefinedV1) onAgentcoreEvaluationPredefinedV1();
        else if (this == AgentcoreEvaluationSimulatedV1) onAgentcoreEvaluationSimulatedV1();
        else if (this == ThirdPartyEvaluationV1) onThirdPartyEvaluationV1();
        else otherwise(Value);
    }
}
