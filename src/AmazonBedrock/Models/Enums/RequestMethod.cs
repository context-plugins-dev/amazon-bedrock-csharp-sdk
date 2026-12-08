using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The HTTP method for the payment API request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RequestMethod>))]
public sealed class RequestMethod : OpenStringEnum<RequestMethod>
{
    private RequestMethod(string value) : base(value)
    {
    }

    public static readonly RequestMethod Get = new("GET");

    public static readonly RequestMethod Post = new("POST");

    public static readonly RequestMethod Put = new("PUT");

    public static readonly RequestMethod Delete = new("DELETE");

    public static readonly RequestMethod Patch = new("PATCH");

    public TResult Match<TResult>(Func<TResult> onGet,
        Func<TResult> onPost,
        Func<TResult> onPut,
        Func<TResult> onDelete,
        Func<TResult> onPatch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Get => onGet(),
            _ when this == Post => onPost(),
            _ when this == Put => onPut(),
            _ when this == Delete => onDelete(),
            _ when this == Patch => onPatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onGet,
        Action onPost,
        Action onPut,
        Action onDelete,
        Action onPatch,
        Action<string> otherwise)
    {
        if (this == Get) onGet();
        else if (this == Post) onPost();
        else if (this == Put) onPut();
        else if (this == Delete) onDelete();
        else if (this == Patch) onPatch();
        else otherwise(Value);
    }
}
