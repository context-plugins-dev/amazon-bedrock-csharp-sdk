using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Qualifier>))]
public sealed class Qualifier : OpenStringEnum<Qualifier>
{
    private Qualifier(string value) : base(value)
    {
    }

    public static readonly Qualifier GroundingSource = new("grounding_source");

    public static readonly Qualifier Query = new("query");

    public static readonly Qualifier GuardContent = new("guard_content");

    public TResult Match<TResult>(Func<TResult> onGroundingSource,
        Func<TResult> onQuery,
        Func<TResult> onGuardContent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GroundingSource => onGroundingSource(),
            _ when this == Query => onQuery(),
            _ when this == GuardContent => onGuardContent(),
            _ => otherwise(Value)
        };

    public void Match(Action onGroundingSource, Action onQuery, Action onGuardContent, Action<string> otherwise)
    {
        if (this == GroundingSource) onGroundingSource();
        else if (this == Query) onQuery();
        else if (this == GuardContent) onGuardContent();
        else otherwise(Value);
    }
}
