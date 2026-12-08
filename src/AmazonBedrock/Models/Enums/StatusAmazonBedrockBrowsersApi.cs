using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the browser.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockBrowsersApi>))]
public sealed class StatusAmazonBedrockBrowsersApi : OpenStringEnum<StatusAmazonBedrockBrowsersApi>
{
    private StatusAmazonBedrockBrowsersApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockBrowsersApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockBrowsersApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAmazonBedrockBrowsersApi Ready = new("READY");

    public static readonly StatusAmazonBedrockBrowsersApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockBrowsersApi DeleteFailed = new("DELETE_FAILED");

    public static readonly StatusAmazonBedrockBrowsersApi Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<TResult> onReady,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Ready => onReady(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreateFailed,
        Action onReady,
        Action onDeleting,
        Action onDeleteFailed,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Ready) onReady();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
