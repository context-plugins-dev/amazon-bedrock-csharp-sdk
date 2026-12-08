using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the browser profile deletion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteBrowserProfileResponse>))]
public sealed class StatusDeleteBrowserProfileResponse : OpenStringEnum<StatusDeleteBrowserProfileResponse>
{
    private StatusDeleteBrowserProfileResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteBrowserProfileResponse Ready = new("READY");

    public static readonly StatusDeleteBrowserProfileResponse Deleting = new("DELETING");

    public static readonly StatusDeleteBrowserProfileResponse Deleted = new("DELETED");

    public static readonly StatusDeleteBrowserProfileResponse Saving = new("SAVING");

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
