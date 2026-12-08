using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the data source. The following statuses are possible: Available – The data source has been created and is ready for ingestion into the knowledge base. Deleting – The data source is being deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockDataSourcesApi>))]
public sealed class StatusAmazonBedrockDataSourcesApi : OpenStringEnum<StatusAmazonBedrockDataSourcesApi>
{
    private StatusAmazonBedrockDataSourcesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockDataSourcesApi Available = new("AVAILABLE");

    public static readonly StatusAmazonBedrockDataSourcesApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockDataSourcesApi DeleteUnsuccessful = new("DELETE_UNSUCCESSFUL");

    public static readonly StatusAmazonBedrockDataSourcesApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockDataSourcesApi Updating = new("UPDATING");

    public static readonly StatusAmazonBedrockDataSourcesApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteUnsuccessful,
        Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteUnsuccessful => onDeleteUnsuccessful(),
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onDeleting,
        Action onDeleteUnsuccessful,
        Action onCreating,
        Action onUpdating,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteUnsuccessful) onDeleteUnsuccessful();
        else if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
