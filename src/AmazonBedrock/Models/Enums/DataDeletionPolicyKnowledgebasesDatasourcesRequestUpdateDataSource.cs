using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data deletion policy for the data source that you want to update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataDeletionPolicyKnowledgebasesDatasourcesRequestUpdateDataSource>))]
public sealed class DataDeletionPolicyKnowledgebasesDatasourcesRequestUpdateDataSource : OpenStringEnum<DataDeletionPolicyKnowledgebasesDatasourcesRequestUpdateDataSource>
{
    private DataDeletionPolicyKnowledgebasesDatasourcesRequestUpdateDataSource(string value) : base(value)
    {
    }

    public static readonly DataDeletionPolicyKnowledgebasesDatasourcesRequestUpdateDataSource Retain = new("RETAIN");

    public static readonly DataDeletionPolicyKnowledgebasesDatasourcesRequestUpdateDataSource Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onRetain, Func<TResult> onDelete, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Retain => onRetain(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetain, Action onDelete, Action<string> otherwise)
    {
        if (this == Retain) onRetain();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
