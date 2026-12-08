using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the extraction job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusExtractionJobMetadata>))]
public sealed class StatusExtractionJobMetadata : OpenStringEnum<StatusExtractionJobMetadata>
{
    private StatusExtractionJobMetadata(string value) : base(value)
    {
    }

    public static readonly StatusExtractionJobMetadata Failed = new("FAILED");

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
