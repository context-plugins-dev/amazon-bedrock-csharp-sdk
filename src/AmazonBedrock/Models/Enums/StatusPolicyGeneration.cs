using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of this policy generation request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusPolicyGeneration>))]
public sealed class StatusPolicyGeneration : OpenStringEnum<StatusPolicyGeneration>
{
    private StatusPolicyGeneration(string value) : base(value)
    {
    }

    public static readonly StatusPolicyGeneration Generating = new("GENERATING");

    public static readonly StatusPolicyGeneration Generated = new("GENERATED");

    public static readonly StatusPolicyGeneration GenerateFailed = new("GENERATE_FAILED");

    public static readonly StatusPolicyGeneration DeleteFailed = new("DELETE_FAILED");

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
