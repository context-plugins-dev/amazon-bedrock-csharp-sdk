using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The operation to be performed by DataAutomationLibraryIngestionJob
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationTypeDataAutomationLibrariesLibraryIngestionJobsRequest>))]
public sealed class OperationTypeDataAutomationLibrariesLibraryIngestionJobsRequest : OpenStringEnum<OperationTypeDataAutomationLibrariesLibraryIngestionJobsRequest>
{
    private OperationTypeDataAutomationLibrariesLibraryIngestionJobsRequest(string value) : base(value)
    {
    }

    public static readonly OperationTypeDataAutomationLibrariesLibraryIngestionJobsRequest Upsert = new("UPSERT");

    public static readonly OperationTypeDataAutomationLibrariesLibraryIngestionJobsRequest Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onUpsert, Func<TResult> onDelete, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Upsert => onUpsert(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpsert, Action onDelete, Action<string> otherwise)
    {
        if (this == Upsert) onUpsert();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
