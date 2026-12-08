using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The validation mode for the policy update. Determines how Cedar analyzer validation results are handled during policy updates. FAIL_ON_ANY_FINDINGS runs the Cedar analyzer and fails the update if validation issues are detected, ensuring the policy conforms to the Cedar schema and tool context. IGNORE_ALL_FINDINGS runs the Cedar analyzer but allows updates despite validation warnings. Use FAIL_ON_ANY_FINDINGS to ensure policy correctness during updates, especially when modifying policy logic or conditions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValidationModePolicyEnginesPoliciesRequest>))]
public sealed class ValidationModePolicyEnginesPoliciesRequest : OpenStringEnum<ValidationModePolicyEnginesPoliciesRequest>
{
    private ValidationModePolicyEnginesPoliciesRequest(string value) : base(value)
    {
    }

    public static readonly ValidationModePolicyEnginesPoliciesRequest FailOnAnyFindings = new("FAIL_ON_ANY_FINDINGS");

    public static readonly ValidationModePolicyEnginesPoliciesRequest IgnoreAllFindings = new("IGNORE_ALL_FINDINGS");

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
