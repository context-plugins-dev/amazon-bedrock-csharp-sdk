using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of recommendation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockRecommendationsApi>))]
public sealed class TypeAmazonBedrockRecommendationsApi : OpenStringEnum<TypeAmazonBedrockRecommendationsApi>
{
    private TypeAmazonBedrockRecommendationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockRecommendationsApi SystemPromptRecommendation = new(
        "SYSTEM_PROMPT_RECOMMENDATION");

    public static readonly TypeAmazonBedrockRecommendationsApi ToolDescriptionRecommendation = new(
        "TOOL_DESCRIPTION_RECOMMENDATION");

    public TResult Match<TResult>(Func<TResult> onSystemPromptRecommendation,
        Func<TResult> onToolDescriptionRecommendation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SystemPromptRecommendation => onSystemPromptRecommendation(),
            _ when this == ToolDescriptionRecommendation => onToolDescriptionRecommendation(),
            _ => otherwise(Value)
        };

    public void Match(Action onSystemPromptRecommendation,
        Action onToolDescriptionRecommendation,
        Action<string> otherwise)
    {
        if (this == SystemPromptRecommendation) onSystemPromptRecommendation();
        else if (this == ToolDescriptionRecommendation) onToolDescriptionRecommendation();
        else otherwise(Value);
    }
}
