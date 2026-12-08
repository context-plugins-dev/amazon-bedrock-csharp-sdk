using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Knowledge base can split your source data into chunks. A chunk refers to an excerpt from a data source that is returned when the knowledge base that it belongs to is queried. You have the following options for chunking your data. If you opt for NONE, then you may want to pre-process your files by splitting them up such that each file corresponds to a chunk. FIXED_SIZE – Amazon Bedrock splits your source data into chunks of the approximate size that you set in the fixedSizeChunkingConfiguration. HIERARCHICAL – Split documents into layers of chunks where the first layer contains large chunks, an
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChunkingStrategy>))]
public sealed class ChunkingStrategy : OpenStringEnum<ChunkingStrategy>
{
    private ChunkingStrategy(string value) : base(value)
    {
    }

    public static readonly ChunkingStrategy FixedSize = new("FIXED_SIZE");

    public static readonly ChunkingStrategy None = new("NONE");

    public static readonly ChunkingStrategy Hierarchical = new("HIERARCHICAL");

    public static readonly ChunkingStrategy Semantic = new("SEMANTIC");

    public TResult Match<TResult>(Func<TResult> onFixedSize,
        Func<TResult> onNone,
        Func<TResult> onHierarchical,
        Func<TResult> onSemantic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FixedSize => onFixedSize(),
            _ when this == None => onNone(),
            _ when this == Hierarchical => onHierarchical(),
            _ when this == Semantic => onSemantic(),
            _ => otherwise(Value)
        };

    public void Match(Action onFixedSize,
        Action onNone,
        Action onHierarchical,
        Action onSemantic,
        Action<string> otherwise)
    {
        if (this == FixedSize) onFixedSize();
        else if (this == None) onNone();
        else if (this == Hierarchical) onHierarchical();
        else if (this == Semantic) onSemantic();
        else otherwise(Value);
    }
}
