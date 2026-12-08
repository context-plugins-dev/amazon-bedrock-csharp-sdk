using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockDataAutomationLibrariesApi>))]
public sealed class StatusAmazonBedrockDataAutomationLibrariesApi : OpenStringEnum<StatusAmazonBedrockDataAutomationLibrariesApi>
{
    private StatusAmazonBedrockDataAutomationLibrariesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockDataAutomationLibrariesApi Active = new("ACTIVE");

    public static readonly StatusAmazonBedrockDataAutomationLibrariesApi Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onDeleting, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeleting, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
