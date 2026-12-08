using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of the memory strategy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeMemoryStrategy>))]
public sealed class TypeMemoryStrategy : OpenStringEnum<TypeMemoryStrategy>
{
    private TypeMemoryStrategy(string value) : base(value)
    {
    }

    public static readonly TypeMemoryStrategy Semantic = new("SEMANTIC");

    public static readonly TypeMemoryStrategy Summarization = new("SUMMARIZATION");

    public static readonly TypeMemoryStrategy UserPreference = new("USER_PREFERENCE");

    public static readonly TypeMemoryStrategy Custom = new("CUSTOM");

    public static readonly TypeMemoryStrategy Episodic = new("EPISODIC");

    public TResult Match<TResult>(Func<TResult> onSemantic,
        Func<TResult> onSummarization,
        Func<TResult> onUserPreference,
        Func<TResult> onCustom,
        Func<TResult> onEpisodic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Semantic => onSemantic(),
            _ when this == Summarization => onSummarization(),
            _ when this == UserPreference => onUserPreference(),
            _ when this == Custom => onCustom(),
            _ when this == Episodic => onEpisodic(),
            _ => otherwise(Value)
        };

    public void Match(Action onSemantic,
        Action onSummarization,
        Action onUserPreference,
        Action onCustom,
        Action onEpisodic,
        Action<string> otherwise)
    {
        if (this == Semantic) onSemantic();
        else if (this == Summarization) onSummarization();
        else if (this == UserPreference) onUserPreference();
        else if (this == Custom) onCustom();
        else if (this == Episodic) onEpisodic();
        else otherwise(Value);
    }
}
