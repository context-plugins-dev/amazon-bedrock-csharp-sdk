using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The membership type indicating the scope of the user entry.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDocumentAclUser>))]
public sealed class TypeDocumentAclUser : OpenStringEnum<TypeDocumentAclUser>
{
    private TypeDocumentAclUser(string value) : base(value)
    {
    }

    public static readonly TypeDocumentAclUser KnowledgeBase = new("KNOWLEDGE_BASE");

    public static readonly TypeDocumentAclUser DataSource = new("DATA_SOURCE");

    public TResult Match<TResult>(Func<TResult> onKnowledgeBase,
        Func<TResult> onDataSource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KnowledgeBase => onKnowledgeBase(),
            _ when this == DataSource => onDataSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onKnowledgeBase, Action onDataSource, Action<string> otherwise)
    {
        if (this == KnowledgeBase) onKnowledgeBase();
        else if (this == DataSource) onDataSource();
        else otherwise(Value);
    }
}
