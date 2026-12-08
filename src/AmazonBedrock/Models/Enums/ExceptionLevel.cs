using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The level of detail in error messages returned when invoking the gateway. If the value is DEBUG, granular exception messages are returned to help a user debug the gateway. If the value is omitted, a generic error message is returned to the end user.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExceptionLevel>))]
public sealed class ExceptionLevel : OpenStringEnum<ExceptionLevel>
{
    private ExceptionLevel(string value) : base(value)
    {
    }

    public static readonly ExceptionLevel Debug = new("DEBUG");

    public TResult Match<TResult>(Func<TResult> onDebug, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Debug => onDebug(),
            _ => otherwise(Value)
        };

    public void Match(Action onDebug, Action<string> otherwise)
    {
        if (this == Debug) onDebug();
        else otherwise(Value);
    }
}
