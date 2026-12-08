using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the browser profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantXlduss>))]
public sealed class StatusVariantXlduss : OpenStringEnum<StatusVariantXlduss>
{
    private StatusVariantXlduss(string value) : base(value)
    {
    }

    public static readonly StatusVariantXlduss Ready = new("READY");

    public static readonly StatusVariantXlduss Deleting = new("DELETING");

    public static readonly StatusVariantXlduss Deleted = new("DELETED");

    public static readonly StatusVariantXlduss Saving = new("SAVING");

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
