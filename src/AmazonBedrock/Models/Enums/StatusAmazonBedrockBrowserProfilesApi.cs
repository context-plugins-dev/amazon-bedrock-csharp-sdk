using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the browser profile. Possible values include READY, SAVING, DELETING, and DELETED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockBrowserProfilesApi>))]
public sealed class StatusAmazonBedrockBrowserProfilesApi : OpenStringEnum<StatusAmazonBedrockBrowserProfilesApi>
{
    private StatusAmazonBedrockBrowserProfilesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockBrowserProfilesApi Ready = new("READY");

    public static readonly StatusAmazonBedrockBrowserProfilesApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockBrowserProfilesApi Deleted = new("DELETED");

    public static readonly StatusAmazonBedrockBrowserProfilesApi Saving = new("SAVING");

    public TResult Match<TResult>(Func<TResult> onReady,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onSaving,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Saving => onSaving(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady, Action onDeleting, Action onDeleted, Action onSaving, Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Saving) onSaving();
        else otherwise(Value);
    }
}
