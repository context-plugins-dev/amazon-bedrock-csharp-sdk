using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the custom model. Possible values include: Creating - The model is being created and validated. Active - The model has been successfully created and is ready for use. Failed - The model creation process failed. Check the failureMessage field for details.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModelStatusGetCustomModelResponse>))]
public sealed class ModelStatusGetCustomModelResponse : OpenStringEnum<ModelStatusGetCustomModelResponse>
{
    private ModelStatusGetCustomModelResponse(string value) : base(value)
    {
    }

    public static readonly ModelStatusGetCustomModelResponse Active = new("Active");

    public static readonly ModelStatusGetCustomModelResponse Creating = new("Creating");

    public static readonly ModelStatusGetCustomModelResponse Failed = new("Failed");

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
