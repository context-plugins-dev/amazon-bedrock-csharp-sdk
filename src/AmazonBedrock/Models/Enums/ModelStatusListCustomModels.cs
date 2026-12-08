using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ModelStatusListCustomModels>))]
public sealed class ModelStatusListCustomModels : OpenStringEnum<ModelStatusListCustomModels>
{
    private ModelStatusListCustomModels(string value) : base(value)
    {
    }

    public static readonly ModelStatusListCustomModels Active = new("Active");

    public static readonly ModelStatusListCustomModels Creating = new("Creating");

    public static readonly ModelStatusListCustomModels Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCreating,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Creating => onCreating(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onCreating, Action onFailed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Creating) onCreating();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
