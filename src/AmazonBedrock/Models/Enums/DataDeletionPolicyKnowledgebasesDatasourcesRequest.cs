using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data deletion policy for the data source. You can set the data deletion policy to: DELETE: Deletes all data from your data source that’s converted into vector embeddings upon deletion of a knowledge base or data source resource. Note that the vector store itself is not deleted, only the data. This flag is ignored if an Amazon Web Services account is deleted. RETAIN: Retains all data from your data source that’s converted into vector embeddings upon deletion of a knowledge base or data source resource. Note that the vector store itself is not deleted if you delete a knowledge base or data s
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataDeletionPolicyKnowledgebasesDatasourcesRequest>))]
public sealed class DataDeletionPolicyKnowledgebasesDatasourcesRequest : OpenStringEnum<DataDeletionPolicyKnowledgebasesDatasourcesRequest>
{
    private DataDeletionPolicyKnowledgebasesDatasourcesRequest(string value) : base(value)
    {
    }

    public static readonly DataDeletionPolicyKnowledgebasesDatasourcesRequest Retain = new("RETAIN");

    public static readonly DataDeletionPolicyKnowledgebasesDatasourcesRequest Delete = new("DELETE");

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
