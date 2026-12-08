using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of foundation model configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFoundationModelConfiguration>))]
public sealed class TypeFoundationModelConfiguration : OpenStringEnum<TypeFoundationModelConfiguration>
{
    private TypeFoundationModelConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeFoundationModelConfiguration BedrockFoundationModel = new("BEDROCK_FOUNDATION_MODEL");

    public static readonly TypeFoundationModelConfiguration MantleFoundationModel = new("MANTLE_FOUNDATION_MODEL");

    public TResult Match<TResult>(Func<TResult> onBedrockFoundationModel,
        Func<TResult> onMantleFoundationModel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BedrockFoundationModel => onBedrockFoundationModel(),
            _ when this == MantleFoundationModel => onMantleFoundationModel(),
            _ => otherwise(Value)
        };

    public void Match(Action onBedrockFoundationModel, Action onMantleFoundationModel, Action<string> otherwise)
    {
        if (this == BedrockFoundationModel) onBedrockFoundationModel();
        else if (this == MantleFoundationModel) onMantleFoundationModel();
        else otherwise(Value);
    }
}
