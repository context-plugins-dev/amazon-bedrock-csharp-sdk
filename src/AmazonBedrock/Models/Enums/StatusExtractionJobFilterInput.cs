using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the extraction job. If specified, only extraction jobs with this status are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusExtractionJobFilterInput>))]
public sealed class StatusExtractionJobFilterInput : OpenStringEnum<StatusExtractionJobFilterInput>
{
    private StatusExtractionJobFilterInput(string value) : base(value)
    {
    }

    public static readonly StatusExtractionJobFilterInput Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
