using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Mode for sensitive data detection
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetectionMode>))]
public sealed class DetectionMode : OpenStringEnum<DetectionMode>
{
    private DetectionMode(string value) : base(value)
    {
    }

    public static readonly DetectionMode Detection = new("DETECTION");

    public static readonly DetectionMode DetectionAndRedaction = new("DETECTION_AND_REDACTION");

    public TResult Match<TResult>(Func<TResult> onDetection,
        Func<TResult> onDetectionAndRedaction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Detection => onDetection(),
            _ when this == DetectionAndRedaction => onDetectionAndRedaction(),
            _ => otherwise(Value)
        };

    public void Match(Action onDetection, Action onDetectionAndRedaction, Action<string> otherwise)
    {
        if (this == Detection) onDetection();
        else if (this == DetectionAndRedaction) onDetectionAndRedaction();
        else otherwise(Value);
    }
}
