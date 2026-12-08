using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The ingestion status of the document. The following statuses are possible: STARTING – You submitted the ingestion job containing the document. PENDING – The document is waiting to be ingested. IN_PROGRESS – The document is being ingested. INDEXED – The document was successfully indexed. PARTIALLY_INDEXED – The document was partially indexed. METADATA_PARTIALLY_INDEXED – You submitted metadata for an existing document and it was partially indexed. METADATA_UPDATE_FAILED – You submitted a metadata update for an existing document but it failed. FAILED – The document failed to be ingested. NOT_FOU
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockDocumentsApi>))]
public sealed class StatusAmazonBedrockDocumentsApi : OpenStringEnum<StatusAmazonBedrockDocumentsApi>
{
    private StatusAmazonBedrockDocumentsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockDocumentsApi Indexed = new("INDEXED");

    public static readonly StatusAmazonBedrockDocumentsApi PartiallyIndexed = new("PARTIALLY_INDEXED");

    public static readonly StatusAmazonBedrockDocumentsApi Pending = new("PENDING");

    public static readonly StatusAmazonBedrockDocumentsApi Failed = new("FAILED");

    public static readonly StatusAmazonBedrockDocumentsApi MetadataPartiallyIndexed = new("METADATA_PARTIALLY_INDEXED");

    public static readonly StatusAmazonBedrockDocumentsApi MetadataUpdateFailed = new("METADATA_UPDATE_FAILED");

    public static readonly StatusAmazonBedrockDocumentsApi Ignored = new("IGNORED");

    public static readonly StatusAmazonBedrockDocumentsApi NotFound = new("NOT_FOUND");

    public static readonly StatusAmazonBedrockDocumentsApi Starting = new("STARTING");

    public static readonly StatusAmazonBedrockDocumentsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonBedrockDocumentsApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockDocumentsApi DeleteInProgress = new("DELETE_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onIndexed,
        Func<TResult> onPartiallyIndexed,
        Func<TResult> onPending,
        Func<TResult> onFailed,
        Func<TResult> onMetadataPartiallyIndexed,
        Func<TResult> onMetadataUpdateFailed,
        Func<TResult> onIgnored,
        Func<TResult> onNotFound,
        Func<TResult> onStarting,
        Func<TResult> onInProgress,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Indexed => onIndexed(),
            _ when this == PartiallyIndexed => onPartiallyIndexed(),
            _ when this == Pending => onPending(),
            _ when this == Failed => onFailed(),
            _ when this == MetadataPartiallyIndexed => onMetadataPartiallyIndexed(),
            _ when this == MetadataUpdateFailed => onMetadataUpdateFailed(),
            _ when this == Ignored => onIgnored(),
            _ when this == NotFound => onNotFound(),
            _ when this == Starting => onStarting(),
            _ when this == InProgress => onInProgress(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onIndexed,
        Action onPartiallyIndexed,
        Action onPending,
        Action onFailed,
        Action onMetadataPartiallyIndexed,
        Action onMetadataUpdateFailed,
        Action onIgnored,
        Action onNotFound,
        Action onStarting,
        Action onInProgress,
        Action onDeleting,
        Action onDeleteInProgress,
        Action<string> otherwise)
    {
        if (this == Indexed) onIndexed();
        else if (this == PartiallyIndexed) onPartiallyIndexed();
        else if (this == Pending) onPending();
        else if (this == Failed) onFailed();
        else if (this == MetadataPartiallyIndexed) onMetadataPartiallyIndexed();
        else if (this == MetadataUpdateFailed) onMetadataUpdateFailed();
        else if (this == Ignored) onIgnored();
        else if (this == NotFound) onNotFound();
        else if (this == Starting) onStarting();
        else if (this == InProgress) onInProgress();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else otherwise(Value);
    }
}
