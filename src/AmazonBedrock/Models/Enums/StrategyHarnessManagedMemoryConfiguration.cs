using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StrategyHarnessManagedMemoryConfiguration>))]
public sealed class StrategyHarnessManagedMemoryConfiguration : OpenStringEnum<StrategyHarnessManagedMemoryConfiguration>
{
    private StrategyHarnessManagedMemoryConfiguration(string value) : base(value)
    {
    }

    public static readonly StrategyHarnessManagedMemoryConfiguration Semantic = new("SEMANTIC");

    public static readonly StrategyHarnessManagedMemoryConfiguration Summarization = new("SUMMARIZATION");

    public static readonly StrategyHarnessManagedMemoryConfiguration UserPreference = new("USER_PREFERENCE");

    public static readonly StrategyHarnessManagedMemoryConfiguration Episodic = new("EPISODIC");

    public TResult Match<TResult>(Func<TResult> onSemantic,
        Func<TResult> onSummarization,
        Func<TResult> onUserPreference,
        Func<TResult> onEpisodic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Semantic => onSemantic(),
            _ when this == Summarization => onSummarization(),
            _ when this == UserPreference => onUserPreference(),
            _ when this == Episodic => onEpisodic(),
            _ => otherwise(Value)
        };

    public void Match(Action onSemantic,
        Action onSummarization,
        Action onUserPreference,
        Action onEpisodic,
        Action<string> otherwise)
    {
        if (this == Semantic) onSemantic();
        else if (this == Summarization) onSummarization();
        else if (this == UserPreference) onUserPreference();
        else if (this == Episodic) onEpisodic();
        else otherwise(Value);
    }
}
