using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The role that the message plays in the message.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleAmazonBedrockConverseApi>))]
public sealed class RoleAmazonBedrockConverseApi : OpenStringEnum<RoleAmazonBedrockConverseApi>
{
    private RoleAmazonBedrockConverseApi(string value) : base(value)
    {
    }

    public static readonly RoleAmazonBedrockConverseApi User = new("user");

    public static readonly RoleAmazonBedrockConverseApi Assistant = new("assistant");

    public static readonly RoleAmazonBedrockConverseApi System = new("system");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onAssistant,
        Func<TResult> onSystem,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Assistant => onAssistant(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onAssistant, Action onSystem, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Assistant) onAssistant();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}
