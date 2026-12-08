using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether to include or exclude the column during query generation. If you specify EXCLUDE, the column will be ignored. If you specify INCLUDE, all other columns in the table will be ignored.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InclusionQueryGenerationColumn>))]
public sealed class InclusionQueryGenerationColumn : OpenStringEnum<InclusionQueryGenerationColumn>
{
    private InclusionQueryGenerationColumn(string value) : base(value)
    {
    }

    public static readonly InclusionQueryGenerationColumn Include = new("INCLUDE");

    public static readonly InclusionQueryGenerationColumn Exclude = new("EXCLUDE");

    public TResult Match<TResult>(Func<TResult> onInclude, Func<TResult> onExclude, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == Exclude => onExclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onExclude, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == Exclude) onExclude();
        else otherwise(Value);
    }
}
