using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourceOwner>))]
public sealed class ResourceOwner : OpenStringEnum<ResourceOwner>
{
    private ResourceOwner(string value) : base(value)
    {
    }

    public static readonly ResourceOwner Service = new("SERVICE");

    public static readonly ResourceOwner Account = new("ACCOUNT");

    public TResult Match<TResult>(Func<TResult> onService, Func<TResult> onAccount, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Service => onService(),
            _ when this == Account => onAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onService, Action onAccount, Action<string> otherwise)
    {
        if (this == Service) onService();
        else if (this == Account) onAccount();
        else otherwise(Value);
    }
}
