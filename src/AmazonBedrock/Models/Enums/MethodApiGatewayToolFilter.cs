using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MethodApiGatewayToolFilter>))]
public sealed class MethodApiGatewayToolFilter : OpenStringEnum<MethodApiGatewayToolFilter>
{
    private MethodApiGatewayToolFilter(string value) : base(value)
    {
    }

    public static readonly MethodApiGatewayToolFilter Get = new("GET");

    public static readonly MethodApiGatewayToolFilter Delete = new("DELETE");

    public static readonly MethodApiGatewayToolFilter Head = new("HEAD");

    public static readonly MethodApiGatewayToolFilter Options = new("OPTIONS");

    public static readonly MethodApiGatewayToolFilter Patch = new("PATCH");

    public static readonly MethodApiGatewayToolFilter Put = new("PUT");

    public static readonly MethodApiGatewayToolFilter Post = new("POST");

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
