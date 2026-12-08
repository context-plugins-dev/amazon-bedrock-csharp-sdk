using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The source of the evaluator's logic: Amazon Web Services, a third-party library, or you.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Provider>))]
public sealed class Provider : OpenStringEnum<Provider>
{
    private Provider(string value) : base(value)
    {
    }

    public static readonly Provider Aws = new("AWS");

    public static readonly Provider DeepEval = new("DeepEval");

    public static readonly Provider AutoEval = new("AutoEval");

    public static readonly Provider Custom = new("Custom");

    public TResult Match<TResult>(Func<TResult> onAws,
        Func<TResult> onDeepEval,
        Func<TResult> onAutoEval,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aws => onAws(),
            _ when this == DeepEval => onDeepEval(),
            _ when this == AutoEval => onAutoEval(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onAws, Action onDeepEval, Action onAutoEval, Action onCustom, Action<string> otherwise)
    {
        if (this == Aws) onAws();
        else if (this == DeepEval) onDeepEval();
        else if (this == AutoEval) onAutoEval();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
