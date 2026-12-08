using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The invocation endpoint for ModelInvocationJob
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModelInvocationType>))]
public sealed class ModelInvocationType : OpenStringEnum<ModelInvocationType>
{
    private ModelInvocationType(string value) : base(value)
    {
    }

    public static readonly ModelInvocationType InvokeModel = new("InvokeModel");

    public static readonly ModelInvocationType Converse = new("Converse");

    public TResult Match<TResult>(Func<TResult> onInvokeModel,
        Func<TResult> onConverse,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvokeModel => onInvokeModel(),
            _ when this == Converse => onConverse(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvokeModel, Action onConverse, Action<string> otherwise)
    {
        if (this == InvokeModel) onInvokeModel();
        else if (this == Converse) onConverse();
        else otherwise(Value);
    }
}
