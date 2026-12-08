using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The overall result of the test run, indicating whether the policy passed or failed validation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TestRunResult>))]
public sealed class TestRunResult : OpenStringEnum<TestRunResult>
{
    private TestRunResult(string value) : base(value)
    {
    }

    public static readonly TestRunResult Passed = new("PASSED");

    public static readonly TestRunResult Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPassed, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassed, Action onFailed, Action<string> otherwise)
    {
        if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
