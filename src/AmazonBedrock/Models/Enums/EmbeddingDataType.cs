using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data type for the vectors when using a model to convert text into vector embeddings. The model must support the specified data type for vector embeddings. Floating-point (float32) is the default data type, and is supported by most models for vector embeddings. See Supported embeddings models for information on the available models and their vector data types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EmbeddingDataType>))]
public sealed class EmbeddingDataType : OpenStringEnum<EmbeddingDataType>
{
    private EmbeddingDataType(string value) : base(value)
    {
    }

    public static readonly EmbeddingDataType Float32 = new("FLOAT32");

    public static readonly EmbeddingDataType Binary = new("BINARY");

    public TResult Match<TResult>(Func<TResult> onFloat32, Func<TResult> onBinary, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Float32 => onFloat32(),
            _ when this == Binary => onBinary(),
            _ => otherwise(Value)
        };

    public void Match(Action onFloat32, Action onBinary, Action<string> otherwise)
    {
        if (this == Float32) onFloat32();
        else if (this == Binary) onBinary();
        else otherwise(Value);
    }
}
