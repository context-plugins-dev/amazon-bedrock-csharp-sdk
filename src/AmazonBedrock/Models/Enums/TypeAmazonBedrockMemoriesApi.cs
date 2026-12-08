using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of override for the strategy configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockMemoriesApi>))]
public sealed class TypeAmazonBedrockMemoriesApi : OpenStringEnum<TypeAmazonBedrockMemoriesApi>
{
    private TypeAmazonBedrockMemoriesApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockMemoriesApi SemanticOverride = new("SEMANTIC_OVERRIDE");

    public static readonly TypeAmazonBedrockMemoriesApi SummaryOverride = new("SUMMARY_OVERRIDE");

    public static readonly TypeAmazonBedrockMemoriesApi UserPreferenceOverride = new("USER_PREFERENCE_OVERRIDE");

    public static readonly TypeAmazonBedrockMemoriesApi SelfManaged = new("SELF_MANAGED");

    public static readonly TypeAmazonBedrockMemoriesApi EpisodicOverride = new("EPISODIC_OVERRIDE");

    public TResult Match<TResult>(Func<TResult> onSemanticOverride,
        Func<TResult> onSummaryOverride,
        Func<TResult> onUserPreferenceOverride,
        Func<TResult> onSelfManaged,
        Func<TResult> onEpisodicOverride,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SemanticOverride => onSemanticOverride(),
            _ when this == SummaryOverride => onSummaryOverride(),
            _ when this == UserPreferenceOverride => onUserPreferenceOverride(),
            _ when this == SelfManaged => onSelfManaged(),
            _ when this == EpisodicOverride => onEpisodicOverride(),
            _ => otherwise(Value)
        };

    public void Match(Action onSemanticOverride,
        Action onSummaryOverride,
        Action onUserPreferenceOverride,
        Action onSelfManaged,
        Action onEpisodicOverride,
        Action<string> otherwise)
    {
        if (this == SemanticOverride) onSemanticOverride();
        else if (this == SummaryOverride) onSummaryOverride();
        else if (this == UserPreferenceOverride) onUserPreferenceOverride();
        else if (this == SelfManaged) onSelfManaged();
        else if (this == EpisodicOverride) onEpisodicOverride();
        else otherwise(Value);
    }
}
