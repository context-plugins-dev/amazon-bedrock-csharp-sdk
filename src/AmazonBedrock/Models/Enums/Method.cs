using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The HTTP method to expose for the specified path.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Method>))]
public sealed class Method : OpenStringEnum<Method>
{
    private Method(string value) : base(value)
    {
    }

    public static readonly Method Get = new("GET");

    public static readonly Method Delete = new("DELETE");

    public static readonly Method Head = new("HEAD");

    public static readonly Method Options = new("OPTIONS");

    public static readonly Method Patch = new("PATCH");

    public static readonly Method Put = new("PUT");

    public static readonly Method Post = new("POST");

    public TResult Match<TResult>(Func<TResult> onGet,
        Func<TResult> onDelete,
        Func<TResult> onHead,
        Func<TResult> onOptions,
        Func<TResult> onPatch,
        Func<TResult> onPut,
        Func<TResult> onPost,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Get => onGet(),
            _ when this == Delete => onDelete(),
            _ when this == Head => onHead(),
            _ when this == Options => onOptions(),
            _ when this == Patch => onPatch(),
            _ when this == Put => onPut(),
            _ when this == Post => onPost(),
            _ => otherwise(Value)
        };

    public void Match(Action onGet,
        Action onDelete,
        Action onHead,
        Action onOptions,
        Action onPatch,
        Action onPut,
        Action onPost,
        Action<string> otherwise)
    {
        if (this == Get) onGet();
        else if (this == Delete) onDelete();
        else if (this == Head) onHead();
        else if (this == Options) onOptions();
        else if (this == Patch) onPatch();
        else if (this == Put) onPut();
        else if (this == Post) onPost();
        else otherwise(Value);
    }
}
