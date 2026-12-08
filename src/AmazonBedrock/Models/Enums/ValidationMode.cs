using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The validation mode for the policy creation. Determines how Cedar analyzer validation results are handled during policy creation. FAIL_ON_ANY_FINDINGS (default) runs the Cedar analyzer to validate the policy against the Cedar schema and tool context, failing creation if the analyzer detects any validation issues to ensure strict conformance. IGNORE_ALL_FINDINGS runs the Cedar analyzer but allows policy creation even if validation issues are detected, useful for testing or when the policy schema is evolving. Use FAIL_ON_ANY_FINDINGS for production policies to ensure correctness, and IGNORE_ALL_
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValidationMode>))]
public sealed class ValidationMode : OpenStringEnum<ValidationMode>
{
    private ValidationMode(string value) : base(value)
    {
    }

    public static readonly ValidationMode FailOnAnyFindings = new("FAIL_ON_ANY_FINDINGS");

    public static readonly ValidationMode IgnoreAllFindings = new("IGNORE_ALL_FINDINGS");

    public TResult Match<TResult>(Func<TResult> onFailOnAnyFindings,
        Func<TResult> onIgnoreAllFindings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FailOnAnyFindings => onFailOnAnyFindings(),
            _ when this == IgnoreAllFindings => onIgnoreAllFindings(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailOnAnyFindings, Action onIgnoreAllFindings, Action<string> otherwise)
    {
        if (this == FailOnAnyFindings) onFailOnAnyFindings();
        else if (this == IgnoreAllFindings) onIgnoreAllFindings();
        else otherwise(Value);
    }
}
