using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The role of the message sender (e.g., user or assistant).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleAmazonBedrockOperationsApi>))]
public sealed class RoleAmazonBedrockOperationsApi : OpenStringEnum<RoleAmazonBedrockOperationsApi>
{
    private RoleAmazonBedrockOperationsApi(string value) : base(value)
    {
    }

    public static readonly RoleAmazonBedrockOperationsApi User = new("user");

    public static readonly RoleAmazonBedrockOperationsApi Assistant = new("assistant");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onAssistant, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Assistant => onAssistant(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onAssistant, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Assistant) onAssistant();
        else otherwise(Value);
    }
}
