using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the policy generation request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetPolicyGenerationSummaryResponse>))]
public sealed class StatusGetPolicyGenerationSummaryResponse : OpenStringEnum<StatusGetPolicyGenerationSummaryResponse>
{
    private StatusGetPolicyGenerationSummaryResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetPolicyGenerationSummaryResponse Generating = new("GENERATING");

    public static readonly StatusGetPolicyGenerationSummaryResponse Generated = new("GENERATED");

    public static readonly StatusGetPolicyGenerationSummaryResponse GenerateFailed = new("GENERATE_FAILED");

    public static readonly StatusGetPolicyGenerationSummaryResponse DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onGenerating,
        Func<TResult> onGenerated,
        Func<TResult> onGenerateFailed,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Generating => onGenerating(),
            _ when this == Generated => onGenerated(),
            _ when this == GenerateFailed => onGenerateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onGenerating,
        Action onGenerated,
        Action onGenerateFailed,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Generating) onGenerating();
        else if (this == Generated) onGenerated();
        else if (this == GenerateFailed) onGenerateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
